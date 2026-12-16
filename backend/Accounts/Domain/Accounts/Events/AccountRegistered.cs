using FrituurApp.Shared.Domain.DomainEvents;

namespace FrituurApp.Accounts.Domain.Accounts.Events;

public sealed class AccountRegistered(AccountId accountId, Role role)
    : BaseDomainEvent(nameof(AccountRegistered), nameof(Account), "Accounts")
{
    public AccountId AccountId { get; } = accountId;
    public Role Role { get; } = role;
}
