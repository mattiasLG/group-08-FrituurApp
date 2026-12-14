using Aornis;
using FrituurApp.Shared.Domain;

namespace FrituurApp.Tickets.Domain.Tickets;

public interface ITicketRepository : IRepository<Ticket, TicketId>
{
    Task<Optional<Ticket>> ByOrderId(Guid orderId, CancellationToken cancellationToken = default);
}
