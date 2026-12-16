using FrituurApp.Accounts.Domain.Accounts;
using FrituurApp.Accounts.Domain.Accounts.Events;

namespace FrituurApp.Accounts.Domain.Tests;

public sealed class AccountDomainTests
{
    private static readonly DateTime CreatedAt = new(2026, 1, 2, 3, 4, 5, DateTimeKind.Utc);
    private static EmailAddress Email(string value = "customer@example.com") => EmailAddress.Create(value);
    private static Account Create(Role role = Role.Customer, string name = "Test Customer", string hash = "hashed-password") =>
        Account.Register(Email(), name, hash, role, CreatedAt);

    [Theory]
    [InlineData(Role.Customer)]
    [InlineData(Role.Admin)]
    [InlineData(Role.Kitchen)]
    public void Register_ValidAccount_PreservesValuesAndGeneratesId(Role role)
    {
        var account = Create(role);
        Assert.NotEqual(Guid.Empty, account.Id.Value);
        Assert.Equal("customer@example.com", account.Email.Value);
        Assert.Equal("Test Customer", account.DisplayName);
        Assert.Equal("hashed-password", account.PasswordHash);
        Assert.Equal(role, account.Role);
        Assert.Equal(CreatedAt, account.CreatedAtUtc);
    }

    [Fact]
    public void Register_TrimsDisplayName() => Assert.Equal("Customer Name", Create(name: "  Customer Name  ").DisplayName);

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Register_EmptyDisplayName_Throws(string? name) =>
        Assert.Throws<AccountDomainException>(() => Account.Register(Email(), name!, "hash", Role.Customer, CreatedAt));

    [Fact]
    public void Register_DisplayNameOver100Characters_Throws() =>
        Assert.Throws<AccountDomainException>(() => Create(name: new string('a', 101)));

    [Fact]
    public void Register_DisplayNameExactly100Characters_IsAccepted() =>
        Assert.Equal(100, Create(name: new string('a', 100)).DisplayName.Length);

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void Register_EmptyPasswordHash_Throws(string? hash) =>
        Assert.Throws<AccountDomainException>(() => Create(hash: hash!));

    [Fact]
    public void Register_InvalidRole_Throws() =>
        Assert.Throws<AccountDomainException>(() => Account.Register(Email(), "Name", "hash", (Role)999, CreatedAt));

    [Theory]
    [InlineData(DateTimeKind.Local)]
    [InlineData(DateTimeKind.Unspecified)]
    public void Register_NonUtcCreationTime_Throws(DateTimeKind kind) =>
        Assert.Throws<AccountDomainException>(() => Account.Register(Email(), "Name", "hash", Role.Customer, DateTime.SpecifyKind(CreatedAt, kind)));

    [Fact]
    public void Register_NullEmail_Throws() =>
        Assert.Throws<AccountDomainException>(() => Account.Register(null!, "Name", "hash", Role.Customer, CreatedAt));

    [Fact]
    public void Register_ProvidedId_IsPreserved()
    {
        var id = new AccountId(Guid.NewGuid());
        Assert.Equal(id, Account.Register(Email(), "Name", "hash", Role.Customer, CreatedAt, id).Id);
    }

    [Fact]
    public void Register_RaisesAccountRegisteredEvent()
    {
        var account = Create(Role.Kitchen);
        var domainEvent = Assert.IsType<AccountRegistered>(Assert.Single(account.DomainEvents));
        Assert.Equal(account.Id, domainEvent.AccountId);
        Assert.Equal(Role.Kitchen, domainEvent.Role);
    }

    [Fact]
    public void ReplacePasswordHash_ValidHash_ReplacesCurrentHash()
    {
        var account = Create();
        account.ReplacePasswordHash("new-hash");
        Assert.Equal("new-hash", account.PasswordHash);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void ReplacePasswordHash_EmptyHash_Throws(string? hash)
    {
        var account = Create();
        Assert.Throws<AccountDomainException>(() => account.ReplacePasswordHash(hash!));
    }

    [Fact]
    public void AccountId_EqualityUsesGuidValue()
    {
        var value = Guid.NewGuid();
        Assert.Equal(new AccountId(value), new AccountId(value));
        Assert.NotEqual(new AccountId(value), new AccountId(Guid.NewGuid()));
    }

    [Fact]
    public void AccountId_DistinctValuesAreDistinct() => Assert.NotEqual(new AccountId(Guid.NewGuid()), new AccountId(Guid.NewGuid()));
}

public sealed class EmailAddressTests
{
    [Theory]
    [InlineData("person@example.com", "person@example.com")]
    [InlineData("  Person@Example.COM  ", "person@example.com")]
    public void Create_ValidEmail_NormalizesValue(string input, string expected)
    {
        var email = EmailAddress.Create(input);
        Assert.Equal(expected, email.Value);
        Assert.Equal(expected, email.ToString());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData("not-an-email")]
    [InlineData("person@@example.com")]
    [InlineData("person@example.com extra")]
    public void Create_InvalidEmail_Throws(string? input) => Assert.Throws<AccountDomainException>(() => EmailAddress.Create(input!));

    [Fact]
    public void Create_EmailLongerThan254Characters_Throws()
    {
        var tooLong = new string('a', 245) + "@example.com";
        Assert.True(tooLong.Length > EmailAddress.MaxLength);
        Assert.Throws<AccountDomainException>(() => EmailAddress.Create(tooLong));
    }

    [Fact]
    public void Create_EmailAtMaximumLength_IsAccepted()
    {
        var local = new string('a', 248);
        var value = local + "@x.com";
        Assert.Equal(254, value.Length);
        Assert.Equal(value, EmailAddress.Create(value).Value);
    }
}
