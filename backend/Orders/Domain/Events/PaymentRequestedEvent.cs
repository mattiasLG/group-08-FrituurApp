
using FrituurApp.Shared.Domain.DomainEvents;

namespace FrituurApp.Orders.Domain.Events;

public sealed record PaymentRequestedEvent(
    Guid OrderId,
    decimal TotalAmount
) : IDomainEvent
{
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
    public DateTime OccurredOn => OccurredOnUtc;
}
