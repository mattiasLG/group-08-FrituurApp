using FrituurApp.Payments.Domain.Entities;

namespace FrituurApp.Payments.Domain.Events;

public sealed class PaymentResultEvent(
    PaymentId PaymentId,
    OrderId OrderId,
    bool IsSucceeded
    ) : PaymentDomainEvent(nameof(PaymentResultEvent))
{
    public PaymentId PaymentId { get; } = PaymentId;
    public OrderId OrderId { get; } = OrderId;
    public bool IsSucceeded { get; } = IsSucceeded;
}
