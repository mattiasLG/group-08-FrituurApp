using FrituurApp.Tickets.Domain.Entities;
using FrituurApp.Tickets.Domain.Enums;
using FrituurApp.Tickets.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace FrituurApp.Tickets.Infrastructure.Persistence.Repositories;

public sealed class TicketRepository(TicketsDbContext dbContext) : ITicketRepository
{
    public async Task AddAsync(Ticket ticket, CancellationToken cancellationToken = default)
    {
        await dbContext.Tickets.AddAsync(ticket, cancellationToken);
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

}
