using FrituurApp.Tickets.Application.Exceptions;
using FrituurApp.Tickets.Application.Ports;
using FrituurApp.Tickets.Domain.Entities;
using FrituurApp.Tickets.Domain.Enums;
using FrituurApp.Tickets.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace FrituurApp.Tickets.Infrastructure.Persistence;

public sealed class TicketsUnitOfWork(TicketsDbContext context, ITicketRepository repository)
    : ITicketsUnitOfWork
{
    public Task<Ticket?> GetTicketAsync(Guid id, CancellationToken cancellationToken = default) =>
        repository.GetByIdAsync(id, cancellationToken);

    public Task<Ticket?> GetTicketByOrderAsync(Guid orderId, CancellationToken cancellationToken = default) =>
        repository.GetByOrderIdAsync(orderId, cancellationToken);

    public Task<IReadOnlyList<Ticket>> GetTicketsAsync(
        IReadOnlyCollection<TicketStatus> statuses, CancellationToken cancellationToken = default) =>
        repository.GetByStatusesAsync(statuses, cancellationToken);

    public Task AddTicketAsync(Ticket ticket, CancellationToken cancellationToken = default) =>
        repository.AddAsync(ticket, cancellationToken);

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new TicketConflictException("The ticket was changed by someone else. Reload and try again.");
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException
            { SqlState: PostgresErrorCodes.UniqueViolation, ConstraintName: "IX_tickets_OrderId" })
        {
            throw new TicketConflictException("This order already has a ticket.");
        }
    }
}
