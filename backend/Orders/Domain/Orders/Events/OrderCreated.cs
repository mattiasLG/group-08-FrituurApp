namespace FrituurApp.Orders.Domain.Orders.Events;

public sealed class OrderCreated(OrderId orderId) : OrderDomainEvent(nameof(OrderCreated))
{
    public OrderId OrderId { get; private init; } = orderId;
}
