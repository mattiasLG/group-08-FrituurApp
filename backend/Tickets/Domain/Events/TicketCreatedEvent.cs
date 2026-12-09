using FrituurApp.Shared.Domain.DomainEvents;

namespace FrituurApp.Tickets.Domain.Events;

public sealed record TicketCreatedEvent(Guid TicketId, Guid OrderId) : IDomainEvent
{
    public DateTime OccurredOnUtc {get;} = DateTime.UtcNow;
    public DateTime OccurredOn => OccurredOnUtc;
}
