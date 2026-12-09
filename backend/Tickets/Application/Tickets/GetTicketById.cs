using Aornis;
using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Tickets.Application.Contracts.Data;
using FrituurApp.Tickets.Application.Contracts.Ports;

namespace FrituurApp.Tickets.Application.Tickets;

public sealed class GetTicketById(
    ITicketByIdQuery ticketByIdQuery
) : IUseCase<GetTicketByIdInput, Optional<TicketData>>
{
    public Task<Optional<TicketData>> Execute(GetTicketByIdInput input, CancellationToken cancellationToken = default)
    {
        return ticketByIdQuery.Fetch(input.TicketId, cancellationToken);
    }
}
