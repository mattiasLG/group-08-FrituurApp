using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Tickets.Domain.Entities;
using FrituurApp.Tickets.Domain.Enums;

namespace FrituurApp.Tickets.Application.Ports;

public interface ITicketsUnitOfWork : IUnitOfWork
{
    Task<Ticket?> GetTicketAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Ticket?> GetTicketByOrderAsync(Guid orderId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Ticket>> GetTicketsAsync(
        IReadOnlyCollection<TicketStatus> statuses, CancellationToken cancellationToken = default);
    Task AddTicketAsync(Ticket ticket, CancellationToken cancellationToken = default);
}
