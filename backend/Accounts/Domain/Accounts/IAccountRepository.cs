using Aornis;
using FrituurApp.Shared.Domain;

namespace FrituurApp.Accounts.Domain.Accounts;

public interface IAccountRepository : IRepository<Account, AccountId>
{
    Task<Optional<Account>> ByEmail(EmailAddress email);
}
