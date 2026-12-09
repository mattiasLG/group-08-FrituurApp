using FrituurApp.Tickets.Domain.Enums;
using FrituurApp.Shared.Domain.DomainEvents;

namespace FrituurApp.Tickets.Domain.Events;

public sealed record TicketStatusChangedEvent(
    Guid TicketId,
    Guid OrderId,
    TicketStatus Status,
    int Version) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
    public DateTime OccurredOn => OccurredOnUtc;
}
