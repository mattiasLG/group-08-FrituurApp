using FrituurApp.Orders.Domain.Orders;

namespace FrituurApp.Orders.Application.Orders;

public sealed record UpdateOrderStatusInput(
    Guid OrderId,
    OrderStatus NewStatus
);
