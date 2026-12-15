using FrituurApp.Accounts.Domain.Accounts.Events;
using FrituurApp.Shared.Domain;

namespace FrituurApp.Accounts.Domain.Accounts;

public sealed class Account : AggregateRoot<AccountId>
{
    public const int DisplayNameMaxLength = 100;

    public EmailAddress Email { get; private set; } = null!;
    public string DisplayName { get; private set; } = null!;
    public string PasswordHash { get; private set; } = null!;
    public Role Role { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    private Account()
    {
    }

    private Account(AccountId id) : base(id)
    {
    }

    /// <param name="passwordHash">Already hashed: the domain never sees the plain password.</param>
    public static Account Register(
        EmailAddress email,
        string displayName,
        string passwordHash,
        Role role,
        DateTime createdAtUtc,
        AccountId? id = null
    )
    {
        Account account = new(id ?? EntityId.New<AccountId>())
        {
            Email = email,
            DisplayName = displayName?.Trim() ?? string.Empty,
            PasswordHash = passwordHash,
            Role = role,
            CreatedAtUtc = createdAtUtc
        };

        account.ValidateState();
        account.RaiseDomainEvent(new AccountRegistered(account.Id, account.Role));

        return account;
    }

    /// <summary>Stores a new hash, e.g. when the hashing algorithm got stronger.</summary>
    public void ReplacePasswordHash(string passwordHash)
    {
        PasswordHash = passwordHash;
        ValidateState();
    }

    public override void ValidateState()
    {
        if (Email is null)
            throw new AccountDomainException("An account needs an e-mail address.");

        if (string.IsNullOrWhiteSpace(DisplayName))
            throw new AccountDomainException("An account needs a name.");

        if (DisplayName.Length > DisplayNameMaxLength)
            throw new AccountDomainException($"A name can have at most {DisplayNameMaxLength} characters.");

        if (string.IsNullOrWhiteSpace(PasswordHash))
            throw new AccountDomainException("An account needs a password.");

        if (!Enum.IsDefined(Role))
            throw new AccountDomainException("The role is not valid.");

        if (CreatedAtUtc.Kind != DateTimeKind.Utc)
            throw new AccountDomainException("Times must be in UTC.");
    }
}
