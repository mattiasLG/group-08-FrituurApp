using FrituurApp.Orders.Application.DTOs;
using FrituurApp.Orders.Domain.Repositories;

namespace FrituurApp.Orders.Application.UseCases.UpdateOrderStatus;

public sealed class UpdateOrderStatusUseCase(
    IOrderRepository orderRepository)
{
    public async Task<OrderStatusDto> HandleAsync(
        UpdateOrderStatusCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var order = await orderRepository.GetByIdAsync(
            command.OrderId,
            cancellationToken);

        if (order is null)
        {
            throw new InvalidOperationException(
                $"Order '{command.OrderId}' was not found.");
        }

        order.SetOrderStatus(command.NewStatus);

        await orderRepository.UpdateAsync(order, cancellationToken);

        return new OrderStatusDto(order.Id, order.Status);
    }
}
