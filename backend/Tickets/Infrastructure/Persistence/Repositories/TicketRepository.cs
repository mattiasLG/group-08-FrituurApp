using FrituurApp.Tickets.Application.Exceptions;
using FrituurApp.Tickets.Domain.Entities;
using FrituurApp.Tickets.Domain.Enums;
using FrituurApp.Tickets.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace FrituurApp.Tickets.Infrastructure.Persistence.Repositories;

public sealed class TicketRepository(TicketsDbContext dbContext) : ITicketRepository
{
    public async Task AddAsync(Ticket ticket, CancellationToken cancellationToken = default)
    {
        dbContext.Tickets.Add(ticket);

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            throw new TicketConflictException($"Order {ticket.OrderId} already has a ticket.");
        }
    }

    public Task<Ticket?> GetByIdAsync(Guid ticketId, CancellationToken cancellationToken = default)
    {
        return dbContext.Tickets.FirstOrDefaultAsync(t => t.Id == ticketId, cancellationToken);
    }

    public Task<Ticket?> GetByOrderIdAsync(Guid orderId, CancellationToken cancellationToken = default)
    {
        return dbContext.Tickets.FirstOrDefaultAsync(t => t.OrderId == orderId, cancellationToken);
    }

    public async Task<IReadOnlyList<Ticket>> GetByStatusesAsync(IReadOnlyCollection<TicketStatus> statuses, CancellationToken cancellationToken = default)
    {
        return await dbContext.Tickets.AsNoTracking().Where(t => statuses.Contains(t.Status)).OrderBy(t => t.CreatedAtUtc).ThenBy(t => t.OrderNumber).ToListAsync(cancellationToken);
    }

    public async Task UpdateAsync(Ticket ticket, CancellationToken cancellationToken = default)
    {
        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {

            throw new TicketConflictException($"Ticket {ticket.Id} was changed by someone else. Reload and try again.");
        }
    }
}