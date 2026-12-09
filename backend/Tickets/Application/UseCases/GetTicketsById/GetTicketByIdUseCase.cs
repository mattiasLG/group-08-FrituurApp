using FrituurApp.Tickets.Application.Common;
using FrituurApp.Tickets.Application.DTOs;
using FrituurApp.Tickets.Application.Exceptions;
using FrituurApp.Tickets.Domain.Repositories;

namespace FrituurApp.Tickets.Application.UseCases.GetTicketById;

public sealed class GetTicketByIdUseCase(ITicketRepository ticketRepository)
{
    public async Task<TicketDto> HandleAsync(
        GetTicketByIdQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        var ticket = await ticketRepository.GetByIdAsync(query.TicketId, cancellationToken)
            ?? throw new TicketNotFoundException(query.TicketId);

        return ticket.ToDto();
    }
}
