using FrituurApp.Orders.Domain.Enums;

namespace FrituurApp.Orders.Application.UseCases.UpdateOrderStatus;

public sealed record UpdateOrderStatusCommand(
    Guid OrderId,
    OrderStatus NewStatus
);
