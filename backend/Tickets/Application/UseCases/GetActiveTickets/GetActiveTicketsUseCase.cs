using FrituurApp.Tickets.Application.Common;
using FrituurApp.Tickets.Application.DTOs;
using FrituurApp.Tickets.Application.Exceptions;
using FrituurApp.Tickets.Domain.Enums;
using FrituurApp.Tickets.Application.Ports;

namespace FrituurApp.Tickets.Application.UseCases.GetActiveTickets;

public sealed class GetActiveTicketsUseCase(ITicketsUnitOfWork unitOfWork)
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

        var tickets = await unitOfWork.GetTicketsAsync(ActiveStatuses, cancellationToken);

        return tickets.Select(ticket => ticket.ToDto()).ToList();
    }
}
