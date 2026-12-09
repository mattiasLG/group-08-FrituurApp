using FrituurApp.Shared.Domain;
using FrituurApp.Tickets.Domain.Entities;
namespace FrituurApp.Tickets.Domain.Repositories;

public interface ITicketRepository : IRepository<Ticket, TicketId>
{
    Task<Ticket?> ByOrderId(Guid orderId, CancellationToken cancellationToken = default);
}
