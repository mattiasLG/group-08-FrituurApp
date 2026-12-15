using FrituurApp.Tickets.Application.Contracts.Data;
using FrituurApp.Tickets.Application.Contracts.Ports;
using FrituurApp.Tickets.Application.Tickets;
using FrituurApp.Tickets.Domain.Tickets;
using FrituurApp.Tickets.Infrastructure.Persistence.EntityFramework.Configuration;
using Microsoft.EntityFrameworkCore;

namespace FrituurApp.Tickets.Infrastructure.Persistence.EntityFramework.Queries;

public sealed class GetActiveTicketsQuery(
    TicketsQueryDbContext context
) : IGetActiveTickets
{
    private static readonly TicketStatus[] ActiveStatuses = [TicketStatus.Waiting, TicketStatus.Preparing];

    public async Task<IReadOnlyList<TicketData>> Fetch()
    {
        List<Ticket> tickets = await context.Tickets
            .Where(ticket => ActiveStatuses.Contains(ticket.Status))
            .OrderBy(ticket => ticket.CreatedAtUtc)
            .ThenBy(ticket => ticket.OrderNumber)
            .ToListAsync();

        return [.. tickets.Select(ticket => ticket.ToData())];
    }
}
