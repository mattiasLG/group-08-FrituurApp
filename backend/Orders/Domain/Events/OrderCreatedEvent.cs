using FrituurApp.Shared.Domain.DomainEvents;

namespace FrituurApp.Orders.Domain.Events;

public sealed record OrderCreatedEvent(Guid OrderId) : IDomainEvent
{
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
    public DateTime OccurredOn => OccurredOnUtc;
}
