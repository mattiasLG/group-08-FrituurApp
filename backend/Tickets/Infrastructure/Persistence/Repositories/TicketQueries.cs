using FrituurApp.Tickets.Application.Common;
using FrituurApp.Tickets.Application.DTOs;
using FrituurApp.Tickets.Application.Ports;
using FrituurApp.Tickets.Domain.Entities;
using FrituurApp.Tickets.Domain.Enums;
using Microsoft.EntityFrameworkCore;
namespace FrituurApp.Tickets.Infrastructure.Persistence.Repositories;

public sealed class TicketQueries(TicketsDbContext context) : IActiveTicketsQuery, ITicketDetailsQuery
{
    public async Task<IReadOnlyList<TicketDto>> Fetch(CancellationToken cancellationToken = default) =>
        (await context.Tickets.AsNoTracking().Where(ticket => ticket.Status != TicketStatus.Done)
            .OrderBy(ticket => ticket.CreatedAtUtc).ThenBy(ticket => ticket.OrderNumber)
            .ToListAsync(cancellationToken)).Select(ticket => ticket.ToDto()).ToList();
    public async Task<TicketDto?> Fetch(Guid id, CancellationToken cancellationToken = default)
    {
        Ticket? ticket = await context.Tickets.AsNoTracking()
            .SingleOrDefaultAsync(ticket => ticket.Id == new TicketId(id), cancellationToken);
        return ticket?.ToDto();
    }
}
