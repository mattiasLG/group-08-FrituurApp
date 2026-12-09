using FrituurApp.Tickets.Domain.Entities;
using FrituurApp.Tickets.Domain.Repositories;
using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Repositories;
using Microsoft.EntityFrameworkCore;
namespace FrituurApp.Tickets.Infrastructure.Persistence.Repositories;

public sealed class TicketRepository(TicketsDbContext context)
    : EfCoreGenericRepository<Ticket, TicketId, TicketsDbContext>(context), ITicketRepository
{
    public Task<Ticket?> ByOrderId(Guid orderId, CancellationToken cancellationToken = default) =>
        Context.Tickets.FirstOrDefaultAsync(ticket => ticket.OrderId == orderId, cancellationToken);
}
