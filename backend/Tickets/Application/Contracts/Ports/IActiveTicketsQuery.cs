using FrituurApp.Tickets.Application.Contracts.Data;

namespace FrituurApp.Tickets.Application.Contracts.Ports;

public interface IActiveTicketsQuery
{
    Task<IReadOnlyList<TicketData>> Fetch(CancellationToken cancellationToken = default);
}
