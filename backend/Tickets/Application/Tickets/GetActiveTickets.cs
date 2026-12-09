using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Tickets.Application.Contracts.Data;
using FrituurApp.Tickets.Application.Contracts.Ports;

namespace FrituurApp.Tickets.Application.Tickets;

public sealed class GetActiveTickets(
    IActiveTicketsQuery activeTicketsQuery
) : IUseCase<GetActiveTicketsInput, IReadOnlyList<TicketData>>
{
    public Task<IReadOnlyList<TicketData>> Execute(GetActiveTicketsInput input, CancellationToken cancellationToken = default)
    {
        return activeTicketsQuery.Fetch(cancellationToken);
    }
}
