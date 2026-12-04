using FrituurApp.Tickets.Application.Common;
using FrituurApp.Tickets.Application.DTOs;
using FrituurApp.Tickets.Application.Exceptions;
using FrituurApp.Tickets.Domain.Enums;
using FrituurApp.Tickets.Domain.Repositories;

namespace FrituurApp.Tickets.Application.UseCases.GetActiveTickets;

public sealed class GetActiveTicketsUseCase(ITicketRepository ticketRepository)
{
    private static readonly TicketStatus[] ActiveStatuses =
    [
        TicketStatus.Waiting,
        TicketStatus.Preparing,
    ];

    public async Task<IReadOnlyList<TicketDto>> HandleAsync(
        GetActiveTicketsQuery query,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentNullException.ThrowIfNull(query);

        var tickets = await ticketRepository.GetByStatusesAsync(ActiveStatuses, cancellationToken);

        return tickets.Select(ticket => ticket.ToDto()).ToList();
    }
}
