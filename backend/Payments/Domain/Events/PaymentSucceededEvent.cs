namespace FrituurApp.Payments.Domain.Events;

public sealed record PaymentSucceededEvent(
    Guid PaymentId,
    Guid OrderId) : IDomainEvent
{
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}
