using Aornis;
using FrituurApp.Accounts.Application.Accounts;
using FrituurApp.Accounts.Application.Contracts.Data;
using FrituurApp.Accounts.Application.Contracts.Ports;
using FrituurApp.Accounts.Domain.Accounts;
using FrituurApp.Shared.Domain;
using FrituurApp.Shared.Exceptions;

namespace FrituurApp.Accounts.Application.Tests;

public sealed class AccountsUseCaseTests
{
    private sealed class FakeAccountRepository : IAccountRepository
    {
        public Dictionary<AccountId, Account> Accounts { get; } = [];
        public int ByEmailCalls { get; private set; }
        public Task<bool> Exists(AccountId id) => Task.FromResult(Accounts.ContainsKey(id));
        public Task<Optional<Account>> ById(AccountId id) => Task.FromResult(Accounts.TryGetValue(id, out var account) ? Optional.Of(account) : Optional<Account>.Empty);
        public Task<Optional<Account>> ByEmail(EmailAddress email)
        {
            ByEmailCalls++;
            var account = Accounts.Values.FirstOrDefault(x => x.Email == email);
            return Task.FromResult(account is null ? Optional<Account>.Empty : Optional.Of(account));
        }
        public Task Save(Account account) { Accounts[account.Id] = account; return Task.CompletedTask; }
        public Task Remove(Account account) { Accounts.Remove(account.Id); return Task.CompletedTask; }
    }

    private sealed class FakeUnitOfWork : IAccountsUnitOfWork
    {
        public FakeAccountRepository Repository { get; } = new();
        public IAggregateRoot? SavedAggregate { get; private set; }
        public int SaveCalls { get; private set; }
        public int DoCalls { get; private set; }
        public Task Save<TRepository>(IAggregateRoot aggregateRoot) where TRepository : IRepository
        {
            SaveCalls++;
            SavedAggregate = aggregateRoot;
            if (aggregateRoot is Account account) Repository.Accounts[account.Id] = account;
            return Task.CompletedTask;
        }
        public Task Do() { DoCalls++; return Task.CompletedTask; }
        public TRepository Repo<TRepository>() where TRepository : IRepository =>
            Repository is TRepository repository ? repository : throw new InvalidOperationException("Repository not found.");
    }

    private sealed class FakePasswordHasher : IPasswordHasher
    {
        public string HashResult { get; set; } = "hashed-password";
        public PasswordCheck VerifyResult { get; set; } = PasswordCheck.Success;
        public List<string> HashedInputs { get; } = [];
        public int VerifyCalls { get; private set; }
        public string? VerifiedHash { get; private set; }
        public string? VerifiedPassword { get; private set; }
        public string Hash(string password) { HashedInputs.Add(password); return HashResult; }
        public PasswordCheck Verify(string passwordHash, string password)
        {
            VerifyCalls++; VerifiedHash = passwordHash; VerifiedPassword = password; return VerifyResult;
        }
    }

    private sealed class FakeTokenIssuer : IAccessTokenIssuer
    {
        public int Calls { get; private set; }
        public Guid? IssuedFor { get; private set; }
        public AccessTokenData Issue(Account account)
        {
            Calls++; IssuedFor = account.Id.Value;
            return new AccessTokenData("test-token", DateTime.UtcNow.AddMinutes(30));
        }
    }

    private sealed class FixedTimeProvider : TimeProvider
    {
        private readonly DateTimeOffset _now;
        public FixedTimeProvider(DateTimeOffset now) => _now = now;
        public override DateTimeOffset GetUtcNow() => _now;
    }

    private static readonly DateTimeOffset Now = new(2026, 2, 3, 4, 5, 6, TimeSpan.Zero);
    private static RegisterCustomerInput ValidRegistration() => new(" Test@Example.com ", "Test Customer", "password123");
    private static Account ExistingAccount(string email = "test@example.com") =>
        Account.Register(EmailAddress.Create(email), "Existing Customer", "stored-hash", Role.Customer, Now.UtcDateTime);

    [Fact]
    public async Task RegisterCustomer_ValidInput_CreatesCustomerHashesPasswordAndCommits()
    {
        var uow = new FakeUnitOfWork(); var hasher = new FakePasswordHasher(); var tokens = new FakeTokenIssuer();
        var sut = new RegisterCustomer(uow, hasher, tokens, new FixedTimeProvider(Now));
        var result = await sut.Execute(ValidRegistration());
        var saved = Assert.IsType<Account>(uow.SavedAggregate);
        Assert.Equal(Role.Customer, saved.Role);
        Assert.Equal("test@example.com", saved.Email.Value);
        Assert.Equal("Test Customer", saved.DisplayName);
        Assert.Equal("hashed-password", saved.PasswordHash);
        Assert.Equal(Now.UtcDateTime, saved.CreatedAtUtc);
        Assert.Equal("password123", Assert.Single(hasher.HashedInputs));
        Assert.Equal(1, uow.SaveCalls); Assert.Equal(1, uow.DoCalls);
        Assert.Equal("test-token", result.AccessToken);
        Assert.Equal(saved.Id.Value, result.Account.Id);
        Assert.Equal("Customer", result.Account.Role);
        Assert.Equal(1, tokens.Calls);
    }

    [Fact]
    public async Task RegisterCustomer_ExistingEmail_ThrowsConflictAndDoesNotSave()
    {
        var uow = new FakeUnitOfWork(); uow.Repository.Accounts.Add(ExistingAccount().Id, ExistingAccount());
        var sut = new RegisterCustomer(uow, new FakePasswordHasher(), new FakeTokenIssuer(), TimeProvider.System);
        await Assert.ThrowsAsync<EmailAlreadyRegisteredException>(() => sut.Execute(ValidRegistration()));
        Assert.Equal(0, uow.SaveCalls); Assert.Equal(0, uow.DoCalls);
    }

    [Theory]
    [InlineData("short")]
    [InlineData("")]
    [InlineData(null)]
    public async Task RegisterCustomer_InvalidPassword_IsRejected(string? password)
    {
        var uow = new FakeUnitOfWork(); var hasher = new FakePasswordHasher();
        var sut = new RegisterCustomer(uow, hasher, new FakeTokenIssuer(), TimeProvider.System);
        await Assert.ThrowsAsync<ArgumentException>(() => sut.Execute(ValidRegistration() with { Password = password! }));
        Assert.Empty(hasher.HashedInputs);
        Assert.Equal(0, uow.SaveCalls);
    }

    [Fact]
    public async Task RegisterCustomer_PasswordOver128Characters_IsRejected()
    {
        var sut = new RegisterCustomer(new FakeUnitOfWork(), new FakePasswordHasher(), new FakeTokenIssuer(), TimeProvider.System);
        await Assert.ThrowsAsync<ArgumentException>(() => sut.Execute(ValidRegistration() with { Password = new string('x', 129) }));
    }

    [Fact]
    public async Task RegisterCustomer_InvalidEmail_IsRejectedBeforePersistence()
    {
        var uow = new FakeUnitOfWork();
        var sut = new RegisterCustomer(uow, new FakePasswordHasher(), new FakeTokenIssuer(), TimeProvider.System);
        await Assert.ThrowsAsync<AccountDomainException>(() => sut.Execute(ValidRegistration() with { Email = "bad-email" }));
        Assert.Equal(0, uow.SaveCalls);
    }

    [Fact]
    public async Task RegisterCustomer_NullInput_Throws()
    {
        var sut = new RegisterCustomer(new FakeUnitOfWork(), new FakePasswordHasher(), new FakeTokenIssuer(), TimeProvider.System);
        await Assert.ThrowsAsync<ArgumentNullException>(() => sut.Execute(null!));
    }

    [Fact]
    public async Task Login_ValidCredentials_ReturnsAccountAndToken()
    {
        var uow = new FakeUnitOfWork(); var account = ExistingAccount(); uow.Repository.Accounts.Add(account.Id, account);
        var hasher = new FakePasswordHasher(); var tokens = new FakeTokenIssuer();
        var result = await new Login(uow, hasher, tokens).Execute(new LoginInput("TEST@example.com", "correct-password"));
        Assert.Equal("test-token", result.AccessToken);
        Assert.Equal(account.Id.Value, result.Account.Id);
        Assert.Equal("test@example.com", result.Account.Email);
        Assert.Equal(1, hasher.VerifyCalls); Assert.Equal("stored-hash", hasher.VerifiedHash);
        Assert.Equal(1, tokens.Calls); Assert.Equal(0, uow.SaveCalls); Assert.Equal(0, uow.DoCalls);
    }

    [Fact]
    public async Task Login_UnknownEmail_PerformsDummyHashAndReturnsGenericFailure()
    {
        var hasher = new FakePasswordHasher(); var tokens = new FakeTokenIssuer(); var uow = new FakeUnitOfWork();
        var exception = await Assert.ThrowsAsync<InvalidCredentialsException>(() => new Login(uow, hasher, tokens).Execute(new LoginInput("missing@example.com", "password123")));
        Assert.Single(hasher.HashedInputs); Assert.Equal(0, hasher.VerifyCalls); Assert.Equal(0, tokens.Calls);
        Assert.Equal("The e-mail address or password is not correct.", exception.Message);
    }

    [Fact]
    public async Task Login_WrongPassword_ReturnsGenericFailure()
    {
        var uow = new FakeUnitOfWork(); var account = ExistingAccount(); uow.Repository.Accounts.Add(account.Id, account);
        var hasher = new FakePasswordHasher { VerifyResult = PasswordCheck.Failed };
        await Assert.ThrowsAsync<InvalidCredentialsException>(() => new Login(uow, hasher, new FakeTokenIssuer()).Execute(new LoginInput("test@example.com", "wrong")));
    }

    [Theory]
    [InlineData("", "password123")]
    [InlineData("test@example.com", "")]
    [InlineData(" ", "password123")]
    public async Task Login_MissingCredentials_ReturnsGenericFailure(string email, string password)
    {
        var hasher = new FakePasswordHasher();
        await Assert.ThrowsAsync<InvalidCredentialsException>(() => new Login(new FakeUnitOfWork(), hasher, new FakeTokenIssuer()).Execute(new LoginInput(email, password)));
        Assert.Empty(hasher.HashedInputs); Assert.Equal(0, hasher.VerifyCalls);
    }

    [Fact]
    public async Task Login_InvalidEmail_ReturnsGenericFailure()
    {
        var hasher = new FakePasswordHasher();
        await Assert.ThrowsAsync<InvalidCredentialsException>(() => new Login(new FakeUnitOfWork(), hasher, new FakeTokenIssuer()).Execute(new LoginInput("not-an-email", "password123")));
    }

    [Fact]
    public async Task Login_RehashNeeded_ReplacesHashAndCommits()
    {
        var uow = new FakeUnitOfWork(); var account = ExistingAccount(); uow.Repository.Accounts.Add(account.Id, account);
        var hasher = new FakePasswordHasher { VerifyResult = PasswordCheck.SuccessRehashNeeded, HashResult = "upgraded-hash" };
        await new Login(uow, hasher, new FakeTokenIssuer()).Execute(new LoginInput("test@example.com", "password123"));
        Assert.Equal("upgraded-hash", account.PasswordHash);
        Assert.Equal(1, uow.SaveCalls); Assert.Equal(1, uow.DoCalls);
    }

    [Fact]
    public async Task Login_SuccessWithoutRehash_DoesNotSave()
    {
        var uow = new FakeUnitOfWork(); var account = ExistingAccount(); uow.Repository.Accounts.Add(account.Id, account);
        await new Login(uow, new FakePasswordHasher(), new FakeTokenIssuer()).Execute(new LoginInput("test@example.com", "password123"));
        Assert.Equal(0, uow.SaveCalls); Assert.Equal(0, uow.DoCalls);
    }

    [Fact]
    public async Task GetAccountById_ExistingAccount_ReturnsMappedData()
    {
        var uow = new FakeUnitOfWork(); var account = ExistingAccount(); uow.Repository.Accounts.Add(account.Id, account);
        var result = await new GetAccountById(uow).Execute(new GetAccountByIdInput(account.Id.Value));
        Assert.Equal(account.Id.Value, result.Id); Assert.Equal("test@example.com", result.Email);
        Assert.Equal("Existing Customer", result.DisplayName); Assert.Equal("Customer", result.Role);
    }

    [Fact]
    public async Task GetAccountById_UnknownAccount_ThrowsNotFound()
    {
        await Assert.ThrowsAsync<NotFoundException>(() => new GetAccountById(new FakeUnitOfWork()).Execute(new GetAccountByIdInput(Guid.NewGuid())));
    }

    [Theory]
    [InlineData("Admin", Role.Admin)]
    [InlineData("Kitchen", Role.Kitchen)]
    [InlineData("kitchen", Role.Kitchen)]
    public async Task EnsureStaffAccount_ValidStaffRole_CreatesAccount(string roleName, Role expectedRole)
    {
        var uow = new FakeUnitOfWork(); var hasher = new FakePasswordHasher();
        var result = await new EnsureStaffAccount(uow, hasher, new FixedTimeProvider(Now)).Execute(new EnsureStaffAccountInput("STAFF@example.com", "Staff Member", "password123", roleName));
        var account = Assert.IsType<Account>(uow.SavedAggregate);
        Assert.Equal(expectedRole, account.Role); Assert.Equal("staff@example.com", account.Email.Value);
        Assert.Equal("hashed-password", account.PasswordHash); Assert.Equal(Now.UtcDateTime, account.CreatedAtUtc);
        Assert.Equal(1, uow.SaveCalls); Assert.Equal(1, uow.DoCalls); Assert.Equal("Admin" == roleName ? "Admin" : expectedRole.ToString(), result.Role);
    }

    [Theory]
    [InlineData("Customer")]
    [InlineData("unknown")]
    [InlineData("")]
    public async Task EnsureStaffAccount_NonStaffRole_IsRejected(string role)
    {
        var uow = new FakeUnitOfWork();
        await Assert.ThrowsAsync<ArgumentException>(() => new EnsureStaffAccount(uow, new FakePasswordHasher(), TimeProvider.System).Execute(new EnsureStaffAccountInput("staff@example.com", "Staff", "password123", role)));
        Assert.Equal(0, uow.SaveCalls);
    }

    [Fact]
    public async Task EnsureStaffAccount_ExistingEmail_ReturnsExistingWithoutChangingPassword()
    {
        var uow = new FakeUnitOfWork(); var existing = ExistingAccount("staff@example.com"); uow.Repository.Accounts.Add(existing.Id, existing);
        var hasher = new FakePasswordHasher();
        var result = await new EnsureStaffAccount(uow, hasher, TimeProvider.System).Execute(new EnsureStaffAccountInput("staff@example.com", "New Name", "password123", "Admin"));
        Assert.Equal(existing.Id.Value, result.Id); Assert.Equal("Customer", result.Role);
        Assert.Empty(hasher.HashedInputs); Assert.Equal(0, uow.SaveCalls); Assert.Equal(0, uow.DoCalls);
    }

    [Fact]
    public async Task EnsureStaffAccount_InvalidPassword_IsRejectedForNewStaff()
    {
        var uow = new FakeUnitOfWork();
        await Assert.ThrowsAsync<ArgumentException>(() => new EnsureStaffAccount(uow, new FakePasswordHasher(), TimeProvider.System).Execute(new EnsureStaffAccountInput("staff@example.com", "Staff", "short", "Admin")));
        Assert.Equal(0, uow.SaveCalls);
    }

    [Theory]
    [InlineData("1234567")]
    [InlineData("")]
    public void PasswordPolicy_RejectsShortOrEmptyPassword(string password) => Assert.Throws<ArgumentException>(() => PasswordPolicy.Ensure(password));

    [Fact]
    public void PasswordPolicy_AcceptsEightCharacters() => PasswordPolicy.Ensure("12345678");
    [Fact]
    public void PasswordPolicy_Accepts128Characters() => PasswordPolicy.Ensure(new string('x', 128));
    [Fact]
    public void PasswordPolicy_Rejects129Characters() => Assert.Throws<ArgumentException>(() => PasswordPolicy.Ensure(new string('x', 129)));
}
