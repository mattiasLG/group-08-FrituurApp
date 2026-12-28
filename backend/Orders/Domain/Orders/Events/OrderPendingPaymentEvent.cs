
using FrituurApp.Shared.Domain.ValueObjects;

namespace FrituurApp.Orders.Domain.Orders.Events;

public sealed class OrderPendingPaymentEvent(
    OrderId OrderId,
    Price TotalAmount
) : OrderDomainEvent(nameof(OrderPendingPaymentEvent))
{
    public OrderId OrderId { get; } = OrderId;
    public Price TotalAmount { get; } = TotalAmount;
}
