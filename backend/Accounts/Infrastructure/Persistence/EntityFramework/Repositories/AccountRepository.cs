using Aornis;
using FrituurApp.Accounts.Domain.Accounts;
using FrituurApp.Accounts.Infrastructure.Persistence.EntityFramework.Configuration;
using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Repositories;
using Microsoft.EntityFrameworkCore;

namespace FrituurApp.Accounts.Infrastructure.Persistence.EntityFramework.Repositories;

public sealed class AccountRepository(AccountsDomainDbContext context)
    : EfCoreGenericRepository<Account, AccountId, AccountsDomainDbContext>(context), IAccountRepository
{
    public override async Task<Optional<Account>> ById(AccountId id)
    {
        return Optional.Of(await _context.Set<Account>().FirstOrDefaultAsync(account => account.Id == id));
    }

    public async Task<Optional<Account>> ByEmail(EmailAddress email)
    {
        return Optional.Of(await _context.Set<Account>().FirstOrDefaultAsync(account => account.Email == email));
    }
}
