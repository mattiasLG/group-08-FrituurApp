using FrituurApp.Tickets.Application.Contracts.Data;

namespace FrituurApp.Tickets.Application.Contracts.Ports;

public interface IGetActiveTickets
{
    Task<IReadOnlyList<TicketData>> Fetch();
}
