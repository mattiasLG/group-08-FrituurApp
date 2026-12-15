using Aornis;
using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Repositories;
using FrituurApp.Tickets.Domain.Tickets;
using FrituurApp.Tickets.Infrastructure.Persistence.EntityFramework.Configuration;
using Microsoft.EntityFrameworkCore;

namespace FrituurApp.Tickets.Infrastructure.Persistence.EntityFramework.Repositories;

public sealed class TicketRepository(TicketsDomainDbContext context)
    : EfCoreGenericRepository<Ticket, TicketId, TicketsDomainDbContext>(context), ITicketRepository
{
    public override async Task<Optional<Ticket>> ById(TicketId id)
    {
        return Optional.Of(await context.Tickets.FirstOrDefaultAsync(ticket => ticket.Id == id));
    }

    public async Task<Optional<Ticket>> ByOrderId(Guid orderId)
    {
        return Optional.Of(await context.Tickets.FirstOrDefaultAsync(ticket => ticket.OrderId == orderId));
    }
}
