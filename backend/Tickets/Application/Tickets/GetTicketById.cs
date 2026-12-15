using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Shared.Exceptions;
using FrituurApp.Tickets.Application.Contracts.Data;
using FrituurApp.Tickets.Application.Contracts.Ports;

namespace FrituurApp.Tickets.Application.Tickets;

public sealed class GetTicketById(
    IGetTicketById query
) : IUseCase<GetTicketByIdInput, TicketData>
{
    public async Task<TicketData> Execute(GetTicketByIdInput input)
    {
        return (await query.Fetch(input.TicketId))
            .OrElseThrow(() => new NotFoundException($"Ticket {input.TicketId} was not found."));
    }
}
