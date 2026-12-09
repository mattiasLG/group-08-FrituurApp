using Aornis;
using FrituurApp.Tickets.Application.Contracts.Data;
using FrituurApp.Tickets.Application.Contracts.Ports;
using FrituurApp.Tickets.Infrastructure.Persistence.EntityFramework.Configuration;
using Microsoft.EntityFrameworkCore;

namespace FrituurApp.Tickets.Infrastructure.Persistence.EntityFramework.Queries;

public sealed class TicketByIdQuery(
    TicketsQueryDbContext context
) : ITicketByIdQuery
{
    public async Task<Optional<TicketData>> Fetch(Guid ticketId, CancellationToken cancellationToken = default)
    {
        TicketData? ticket = await context.Tickets
            .SingleOrDefaultAsync(ticket => ticket.Id == ticketId, cancellationToken);

        return Optional.Of(ticket is null ? null : TicketDataOrdering.WithOrderedItems(ticket));
    }
}
