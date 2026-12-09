using FrituurApp.Shared.Application.Contracts.Ports;

using FrituurApp.Tickets.Application.DTOs;
using FrituurApp.Tickets.Application.Ports;
using FrituurApp.Tickets.Application.Exceptions;
namespace FrituurApp.Tickets.Application.UseCases.GetTicketById;

public sealed class GetTicketByIdUseCase(ITicketDetailsQuery query) : IUseCase<GetTicketByIdQuery, TicketDto>
{
    public async Task<TicketDto> Execute(GetTicketByIdQuery input, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);
        return await query.Fetch(input.TicketId, cancellationToken)
            ?? throw new TicketNotFoundException(input.TicketId);
    }
}
