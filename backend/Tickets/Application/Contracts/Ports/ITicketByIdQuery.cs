using Aornis;
using FrituurApp.Tickets.Application.Contracts.Data;

namespace FrituurApp.Tickets.Application.Contracts.Ports;

public interface ITicketByIdQuery
{
    Task<Optional<TicketData>> Fetch(Guid ticketId, CancellationToken cancellationToken = default);
}
