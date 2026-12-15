using Aornis;
using FrituurApp.Tickets.Application.Contracts.Data;
using FrituurApp.Tickets.Application.Contracts.Ports;
using FrituurApp.Tickets.Application.Tickets;
using FrituurApp.Tickets.Domain.Tickets;
using FrituurApp.Tickets.Infrastructure.Persistence.EntityFramework.Configuration;
using Microsoft.EntityFrameworkCore;

namespace FrituurApp.Tickets.Infrastructure.Persistence.EntityFramework.Queries;

public sealed class GetTicketByIdQuery(
    TicketsQueryDbContext context
) : IGetTicketById
{
    public async Task<Optional<TicketData>> Fetch(Guid ticketId)
    {
        TicketId id = new(ticketId);
        Ticket? ticket = await context.Tickets.FirstOrDefaultAsync(t => t.Id == id);

        return ticket is null ? Optional<TicketData>.Empty : Optional.Of(ticket.ToData());
    }
}
