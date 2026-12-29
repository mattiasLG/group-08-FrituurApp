using FrituurApp.Payments.Domain.Entities;

namespace FrituurApp.Payments.Domain.Events;


public sealed class PaymentFailedEvent(
    PaymentId PaymentId,
    OrderId OrderId) : PaymentDomainEvent(nameof(PaymentFailedEvent))
{
    public PaymentId PaymentId { get; } = PaymentId;
    public OrderId OrderId { get; } = OrderId;
}