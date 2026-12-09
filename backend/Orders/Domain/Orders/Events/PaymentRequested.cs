namespace FrituurApp.Orders.Domain.Orders.Events;

public sealed class PaymentRequested(OrderId orderId, decimal totalAmount) : OrderDomainEvent(nameof(PaymentRequested))
{
    public OrderId OrderId { get; private init; } = orderId;
    public decimal TotalAmount { get; private init; } = totalAmount;
}
