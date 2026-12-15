using FrituurApp.Shared.Domain;

namespace FrituurApp.Accounts.Domain.Accounts;

public sealed class AccountDomainException(string message) : DomainException(message)
{
}
