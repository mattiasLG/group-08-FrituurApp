using Aornis;
using FrituurApp.Tickets.Application.Contracts.Data;

namespace FrituurApp.Tickets.Application.Contracts.Ports;

public interface IGetTicketById
{
    Task<Optional<TicketData>> Fetch(Guid ticketId);
}
