using Aornis;
using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Repositories;
using FrituurApp.Tickets.Domain.Tickets;
using FrituurApp.Tickets.Infrastructure.Persistence.EntityFramework.Configuration;
using Microsoft.EntityFrameworkCore;

namespace FrituurApp.Tickets.Infrastructure.Persistence.EntityFramework.Repositories;

public sealed class TicketRepository
    : EfCoreGenericRepository<Ticket, TicketId, TicketsDomainDbContext>, ITicketRepository
{
    private readonly TicketsDomainDbContext _ticketsContext;

    public TicketRepository(TicketsDomainDbContext context)
        : base(context)
    {
        _ticketsContext = context;
    }

    public override async Task<Optional<Ticket>> ById(TicketId id)
    {
        return Optional.Of(await _ticketsContext.Tickets
            .FirstOrDefaultAsync(ticket => ticket.Id == id));
    }

    public async Task<Optional<Ticket>> ByOrderId(Guid orderId)
    {
        return Optional.Of(await _ticketsContext.Tickets
            .FirstOrDefaultAsync(ticket => ticket.OrderId == orderId));
    }
}