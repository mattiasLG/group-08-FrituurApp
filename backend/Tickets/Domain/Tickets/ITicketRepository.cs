using FrituurApp.Shared.Domain;

namespace FrituurApp.Tickets.Domain.Tickets;

public interface ITicketRepository : IRepository<Ticket, TicketId>
{
    Task<Ticket?> ByOrderId(Guid orderId, CancellationToken cancellationToken = default);
}
