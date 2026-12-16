using FrituurApp.Accounts.Application.Accounts;
using FrituurApp.Accounts.Application.Contracts.Ports;
using FrituurApp.Accounts.Domain.Accounts;
using FrituurApp.Accounts.Infrastructure.Persistence.EntityFramework.Configuration;
using FrituurApp.Shared.Domain;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace FrituurApp.Accounts.Infrastructure.Persistence.EntityFramework;

public sealed class AccountsUnitOfWork(
    AccountsDomainDbContext context,
    IAccountRepository accountRepository
) : IAccountsUnitOfWork
{
    public TRepository Repo<TRepository>() where TRepository : IRepository
    {
        if (accountRepository is TRepository repository)
            return repository;

        throw new InvalidOperationException($"Repository for type {typeof(TRepository).FullName} not found.");
    }

    public Task Save<TRepository>(IAggregateRoot aggregateRoot) where TRepository : IRepository
    {
        if (aggregateRoot is not Account account)
            throw new InvalidOperationException($"Cannot save {aggregateRoot.GetType().Name} in Accounts.");

        return Repo<IAccountRepository>().Save(account);
    }

    public async Task Do()
    {
        List<IAggregateRoot> aggregates = [.. context.ChangeTracker.Entries<IAggregateRoot>().Select(entry => entry.Entity)];

        try
        {
            await context.SaveChangesAsync();
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            // Two registrations with the same e-mail address at the same moment.
            throw new EmailAlreadyRegisteredException();
        }

        aggregates.ForEach(aggregate => aggregate.ClearDomainEvents());
    }
}
