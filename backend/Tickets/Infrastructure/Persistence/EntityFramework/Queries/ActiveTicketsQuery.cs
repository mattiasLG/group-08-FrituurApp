using FrituurApp.Tickets.Application.Contracts.Data;
using FrituurApp.Tickets.Application.Contracts.Ports;
using FrituurApp.Tickets.Infrastructure.Persistence.EntityFramework.Configuration;
using Microsoft.EntityFrameworkCore;

namespace FrituurApp.Tickets.Infrastructure.Persistence.EntityFramework.Queries;

public sealed class ActiveTicketsQuery(
    TicketsQueryDbContext context
) : IActiveTicketsQuery
{
    private const string Done = "Done";

    public async Task<IReadOnlyList<TicketData>> Fetch(CancellationToken cancellationToken = default)
    {
        List<TicketData> tickets = await context.Tickets
            .Where(ticket => ticket.Status != Done)
            .OrderBy(ticket => ticket.CreatedAtUtc)
            .ThenBy(ticket => ticket.OrderNumber)
            .ToListAsync(cancellationToken);

        return [.. tickets.Select(TicketDataOrdering.WithOrderedItems)];
    }
}
