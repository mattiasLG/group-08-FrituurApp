using FrituurApp.Tickets.Domain.Entities;
using FrituurApp.Tickets.Domain.Enums;

namespace FrituurApp.Tickets.Domain.Repositories;

public interface ITicketRepository
{
    Task<Ticket?> GetByIdAsync(Guid ticketId, CancellationToken cancellationToken = default);

    Task<Ticket?> GetByOrderIdAsync(Guid orderId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Ticket>> GetByStatusesAsync(
        IReadOnlyCollection<TicketStatus> statuses,
        CancellationToken cancellationToken = default
    );

    Task AddAsync(Ticket ticket, CancellationToken cancellationToken = default);

    Task UpdateAsync(Ticket ticket, CancellationToken cancellationToken = default);
}
