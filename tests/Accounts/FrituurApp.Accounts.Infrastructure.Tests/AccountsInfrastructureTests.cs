using FrituurApp.Accounts.Application.Contracts.Ports;
using FrituurApp.Accounts.Domain.Accounts;
using FrituurApp.Accounts.Infrastructure.Persistence.EntityFramework;
using FrituurApp.Accounts.Infrastructure.Persistence.EntityFramework.Configuration;
using FrituurApp.Accounts.Infrastructure.Persistence.EntityFramework.Configuration.Vendors;
using FrituurApp.Accounts.Infrastructure.Persistence.EntityFramework.Repositories;
using FrituurApp.Accounts.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;

namespace FrituurApp.Accounts.Infrastructure.Tests;

[Collection(PostgreSqlAccountsCollection.Name)]
public sealed class AccountsPersistenceTests(PostgreSqlAccountsFixture fixture)
{
    private IConfiguration Configuration() => new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
    {
        ["Database:ConnectionString"] = fixture.ConnectionString,
        ["Database:Username"] = "accounts_test",
        ["Database:Password"] = "accounts_test_password"
    }).Build();

    private static Account NewAccount(string email = "persist@example.com", string displayName = "Persistence Test") =>
        Account.Register(EmailAddress.Create(email), displayName, "identity-hash", Role.Customer, DateTime.UtcNow);

    private async Task<PostgresAccountsDomainDbContext> NewContext()
    {
        var context = new PostgresAccountsDomainDbContext(Configuration());
        await context.Database.MigrateAsync();
        return context;
    }

    [Fact]
    public async Task Migration_CreatesAccountsTableAndUniqueEmailIndex()
    {
        await using var context = await NewContext();
        var entity = context.Model.FindEntityType(typeof(Account));
        Assert.NotNull(entity);
        Assert.Equal("accounts", entity.GetTableName());
        Assert.Equal("accounts", entity.GetSchema());
        Assert.Contains(
            entity.GetIndexes(),
            index => index.IsUnique &&
                    index.Properties.Any(property =>
                        property.Name == nameof(Account.Email)));
    }

    [Fact]
    public async Task AccountRepository_SaveAndReadByIdAndEmail_PersistsAccount()
    {
        await using var context = await NewContext();
        var repository = new AccountRepository(context);
        var account = NewAccount();
        await repository.Save(account);
        await context.SaveChangesAsync();

        var byId = (await repository.ById(account.Id)).OrElseThrow(() => new InvalidOperationException("Account not found by ID."));
        var byEmail = (await repository.ByEmail(EmailAddress.Create("PERSIST@example.com"))).OrElseThrow(() => new InvalidOperationException("Account not found by email."));
        Assert.Equal(account.Id, byId.Id);
        Assert.Equal("persist@example.com", byEmail.Email.Value);
        Assert.Equal("Persistence Test", byEmail.DisplayName);
        Assert.Equal("identity-hash", byEmail.PasswordHash);
        Assert.Equal(Role.Customer, byEmail.Role);
    }

    [Fact]
    public async Task AccountRepository_UnknownIdAndEmail_ReturnEmpty()
    {
        await using var context = await NewContext();
        var repository = new AccountRepository(context);
        Assert.False((await repository.ById(new AccountId(Guid.NewGuid()))).HasValue);
        Assert.False((await repository.ByEmail(EmailAddress.Create("missing@example.com"))).HasValue);
    }

    [Fact]
    public async Task AccountsUnitOfWork_RepoSaveAndDo_PersistAndClearDomainEvents()
    {
        await using var context = await NewContext();
        var repository = new AccountRepository(context);
        var uow = new AccountsUnitOfWork(context, repository);
        var account = NewAccount("uow@example.com");
        Assert.Single(account.DomainEvents);

        Assert.Same(repository, uow.Repo<IAccountRepository>());
        await uow.Save<IAccountRepository>(account);
        await uow.Do();

        Assert.Empty(account.DomainEvents);
        Assert.True((await repository.ByEmail(EmailAddress.Create("uow@example.com"))).HasValue);
    }

    [Fact]
    public async Task AccountsUnitOfWork_UnsupportedRepository_Throws()
    {
        await using var context = await NewContext();
        var uow = new AccountsUnitOfWork(context, new AccountRepository(context));
        Assert.Throws<InvalidOperationException>(() => uow.Repo<IUnsupportedRepository>());
    }

    [Fact]
    public async Task AccountsUnitOfWork_DuplicateEmailViolation_ThrowsEmailAlreadyRegistered()
    {
        await using var context = await NewContext();
        var repository = new AccountRepository(context);
        var uow = new AccountsUnitOfWork(context, repository);
        await uow.Save<IAccountRepository>(NewAccount("duplicate@example.com", "First"));
        await uow.Do();
        await uow.Save<IAccountRepository>(NewAccount("duplicate@example.com", "Second"));
        await Assert.ThrowsAsync<FrituurApp.Accounts.Application.Accounts.EmailAlreadyRegisteredException>(() => uow.Do());
    }

    private interface IUnsupportedRepository : FrituurApp.Shared.Domain.IRepository { }
}

public sealed class IdentityPasswordHasherTests
{
    private readonly IdentityPasswordHasher _sut = new();

    [Fact]
    public void Hash_ReturnsNonPlainTextHash() 
    {
        var hash = _sut.Hash("correct horse battery staple");
        Assert.NotEqual("correct horse battery staple", hash);
        Assert.NotEmpty(hash);
    }

    [Fact]
    public void Verify_CorrectPassword_ReturnsSuccess() 
    {
        var hash = _sut.Hash("correct-password");
        Assert.Equal(PasswordCheck.Success, _sut.Verify(hash, "correct-password"));
    }

    [Fact]
    public void Verify_WrongPassword_ReturnsFailed() 
    {
        var hash = _sut.Hash("correct-password");
        Assert.Equal(PasswordCheck.Failed, _sut.Verify(hash, "wrong-password"));
    }

    [Fact]
    public void Hash_SamePassword_UsesDifferentSalts() 
    {
        Assert.NotEqual(_sut.Hash("same-password"), _sut.Hash("same-password"));
    }
}

public sealed class JwtAccessTokenIssuerTests
{
    private static readonly DateTimeOffset Now = new(2026, 4, 5, 6, 7, 8, TimeSpan.Zero);
    private sealed class FixedTimeProvider : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => Now;
    }

    private static Account Account() => FrituurApp.Accounts.Domain.Accounts.Account.Register(
        EmailAddress.Create("jwt@example.com"), "JWT User", "hash", Role.Kitchen, Now.UtcDateTime);

    [Fact]
    public void Issue_CreatesSignedTokenWithExpectedClaimsAndLifetime()
    {
        const string key = "0123456789abcdef0123456789abcdef";
        var options = Options.Create(new JwtOptions { Issuer = "test-issuer", Audience = "test-audience", SigningKey = key, LifetimeMinutes = 45 });
        var environment = new TestHostEnvironment { EnvironmentName = Environments.Production };
        var provider = new JwtSigningKeyProvider(options, environment, NullLogger<JwtSigningKeyProvider>.Instance);
        var account = Account();
        var result = new JwtAccessTokenIssuer(options, provider, new FixedTimeProvider()).Issue(account);
        var token = new JsonWebTokenHandler().ReadJsonWebToken(result.AccessToken);

        Assert.Equal("test-issuer", token.Issuer);
        Assert.Contains("test-audience", token.Audiences);
        Assert.Equal(account.Id.Value.ToString(), token.Claims.First(x => x.Type == AccountClaimTypes.Subject).Value);
        Assert.Equal("jwt@example.com", token.Claims.First(x => x.Type == AccountClaimTypes.Email).Value);
        Assert.Equal("JWT User", token.Claims.First(x => x.Type == AccountClaimTypes.Name).Value);
        Assert.Equal("Kitchen", token.Claims.First(x => x.Type == AccountClaimTypes.Role).Value);
        Assert.Equal(Now.AddMinutes(45).UtcDateTime, result.ExpiresAtUtc);
        Assert.Equal(result.ExpiresAtUtc, token.ValidTo);
    }

    [Fact]
    public void SigningKeyProvider_MissingKeyOutsideDevelopment_Throws()
    {
        var options = Options.Create(new JwtOptions());
        var environment = new TestHostEnvironment { EnvironmentName = Environments.Production };
        Assert.Throws<InvalidOperationException>(() => new JwtSigningKeyProvider(options, environment, NullLogger<JwtSigningKeyProvider>.Instance));
    }

    [Fact]
    public void SigningKeyProvider_ShortKey_Throws()
    {
        var options = Options.Create(new JwtOptions { SigningKey = "too-short" });
        var environment = new TestHostEnvironment { EnvironmentName = Environments.Production };
        Assert.Throws<InvalidOperationException>(() => new JwtSigningKeyProvider(options, environment, NullLogger<JwtSigningKeyProvider>.Instance));
    }

    [Fact]
    public void SigningKeyProvider_ValidKey_IsAccepted()
    {
        var options = Options.Create(new JwtOptions { SigningKey = new string('k', 32) });
        var environment = new TestHostEnvironment { EnvironmentName = Environments.Production };
        var provider = new JwtSigningKeyProvider(options, environment, NullLogger<JwtSigningKeyProvider>.Instance);
        Assert.NotNull(provider.Key);
    }

    private sealed class TestHostEnvironment : IHostEnvironment
    {
        public string EnvironmentName { get; set; } = Environments.Development;
        public string ApplicationName { get; set; } = "Accounts.Tests";
        public string ContentRootPath { get; set; } = AppContext.BaseDirectory;
        public Microsoft.Extensions.FileProviders.IFileProvider ContentRootFileProvider { get; set; } = new Microsoft.Extensions.FileProviders.NullFileProvider();
    }
}
