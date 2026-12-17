using FrituurApp.Payments.Domain.Entities;

namespace FrituurApp.Payments.Domain.Events;

public sealed class PaymentSucceededEvent(
    PaymentId PaymentId,
    OrderId OrderId) : PaymentDomainEvent(nameof(PaymentSucceededEvent))
{
    public PaymentId PaymentId { get; } = PaymentId;
    public OrderId OrderId { get; } = OrderId;
}
