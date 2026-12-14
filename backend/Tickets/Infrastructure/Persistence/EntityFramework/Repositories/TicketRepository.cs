using Aornis;
using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Repositories;
using FrituurApp.Tickets.Domain.Tickets;
using FrituurApp.Tickets.Infrastructure.Persistence.EntityFramework.Configuration;
using Microsoft.EntityFrameworkCore;

namespace FrituurApp.Tickets.Infrastructure.Persistence.EntityFramework.Repositories;

public sealed class TicketRepository(TicketsDbContext context)
    : EfCoreGenericRepository<Ticket, TicketId, TicketsDbContext>(context), ITicketRepository
{
    public async Task<Optional<Ticket>> ByOrderId(Guid orderId, CancellationToken cancellationToken = default)
    {
        Ticket? ticket = await Context.Tickets
            .FirstOrDefaultAsync(ticket => ticket.OrderId == orderId, cancellationToken);

        return Optional.Of(ticket);
    }
}
