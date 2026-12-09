namespace FrituurApp.Payments.Domain.Payments.Events;

public sealed class PaymentSucceeded(PaymentId paymentId, Guid orderId) : PaymentDomainEvent(nameof(PaymentSucceeded))
{
    public PaymentId PaymentId { get; private init; } = paymentId;
    public Guid OrderId { get; private init; } = orderId;
}
