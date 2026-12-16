
namespace FrituurApp.Orders.Domain.Orders.Events;

public sealed class PaymentRequestedEvent(
    OrderId OrderId,
    decimal TotalAmount
) : OrderDomainEvent(nameof(PaymentRequestedEvent))
{
    public OrderId OrderId { get; } = OrderId;
    public decimal TotalAmount { get; } = TotalAmount;
}
