using FrituurApp.Tickets.Application.Common;
using FrituurApp.Tickets.Application.DTOs;
using FrituurApp.Tickets.Application.Exceptions;
using FrituurApp.Tickets.Application.Ports;

namespace FrituurApp.Tickets.Application.UseCases.GetTicketById;

public sealed class GetTicketByIdUseCase(ITicketsUnitOfWork unitOfWork)
{
    public async Task<TicketDto> HandleAsync(
        GetTicketByIdQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        var ticket = await unitOfWork.GetTicketAsync(query.TicketId, cancellationToken)
            ?? throw new TicketNotFoundException(query.TicketId);

        return ticket.ToDto();
    }
}
