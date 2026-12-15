using FrituurApp.Shared.Domain;
using FrituurApp.Shared.Domain.DomainEvents;
using FrituurApp.Tickets.Application.Contracts.Ports;
using FrituurApp.Tickets.Application.Tickets;
using FrituurApp.Tickets.Domain.Tickets;
using FrituurApp.Tickets.Infrastructure.Messaging.DomainEvents;
using FrituurApp.Tickets.Infrastructure.Persistence.EntityFramework.Configuration;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace FrituurApp.Tickets.Infrastructure.Persistence.EntityFramework;

/// <summary>
/// Saves the kitchen changes in one go and only then hands the raised domain events to the policies,
/// so nothing is published for a change that was not stored.
/// </summary>
public sealed class TicketsUnitOfWork(
    TicketsDomainDbContext context,
    ITicketRepository ticketRepository,
    TicketDomainEventDispatcher dispatcher
) : ITicketsUnitOfWork
{
    public TRepository Repo<TRepository>() where TRepository : IRepository
    {
        if (ticketRepository is TRepository repository)
            return repository;

        throw new InvalidOperationException($"Repository for type {typeof(TRepository).FullName} not found.");
    }

    public Task Save<TRepository>(IAggregateRoot aggregateRoot) where TRepository : IRepository
    {
        if (aggregateRoot is not Ticket ticket)
            throw new InvalidOperationException($"Cannot save {aggregateRoot.GetType().Name} in the kitchen.");

        return Repo<ITicketRepository>().Save(ticket);
    }

    public async Task Do()
    {
        List<IAggregateRoot> aggregates = [.. context.ChangeTracker.Entries<IAggregateRoot>().Select(entry => entry.Entity)];
        List<IDomainEvent> domainEvents = [.. aggregates.SelectMany(aggregate => aggregate.DomainEvents)];

        try
        {
            await context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new TicketConflictException("The ticket was changed by someone else. Reload and try again.");
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            throw new TicketConflictException("This order already has a ticket.");
        }

        aggregates.ForEach(aggregate => aggregate.ClearDomainEvents());

        await dispatcher.Dispatch(domainEvents);
    }
}
