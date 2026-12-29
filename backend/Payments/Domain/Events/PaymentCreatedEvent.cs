using FrituurApp.Payments.Domain.Entities;

namespace FrituurApp.Payments.Domain.Events;


public sealed class PaymentCreatedEvent(
    PaymentId PaymentId,
    OrderId OrderId) : PaymentDomainEvent(nameof(PaymentCreatedEvent))
{
    public PaymentId PaymentId { get; } = PaymentId;
    public OrderId OrderId { get; } = OrderId;
}