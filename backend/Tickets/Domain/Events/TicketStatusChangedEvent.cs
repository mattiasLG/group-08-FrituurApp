using FrituurApp.Tickets.Domain.Enums;

namespace FrituurApp.Tickets.Domain.Events;

public sealed record TicketStatusChangedEvent(
    Guid TicketId,
    Guid OrderId,
    TicketStatus Status,
    int version ) : IDomainEvent
{
    public DateTime OccurredOnUtc {get;} = DateTime.UtcNow;
}