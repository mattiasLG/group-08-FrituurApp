using FrituurApp.Orders.Domain.Orders.ValueObjects;

namespace FrituurApp.Orders.Domain.Orders.Events;

public sealed class OrderPendingPaymentEvent(
    OrderId OrderId,
    IEnumerable<OrderItem> items,
    CustomerInformation customer,
    OrderDetails details
    ) : OrderDomainEvent(nameof(OrderCreatedEvent))
{
    public OrderId OrderId { get; } = OrderId;
    public IEnumerable<OrderItem> Items { get; } = items;
    public CustomerInformation Customer { get; } = customer;
    public OrderDetails Details { get; } = details;
}