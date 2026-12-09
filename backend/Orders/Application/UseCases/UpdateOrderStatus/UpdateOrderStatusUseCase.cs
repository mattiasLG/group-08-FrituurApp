using FrituurApp.Orders.Application.DTOs;
using FrituurApp.Orders.Application.Ports;

namespace FrituurApp.Orders.Application.UseCases.UpdateOrderStatus;

public sealed class UpdateOrderStatusUseCase(
    IOrdersUnitOfWork unitOfWork)
{
    public async Task<OrderStatusDto> HandleAsync(
        UpdateOrderStatusCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var order = await unitOfWork.GetOrderAsync(
            command.OrderId,
            cancellationToken);

        if (order is null)
        {
            throw new KeyNotFoundException(
                $"Order '{command.OrderId}' was not found.");
        }

        order.SetOrderStatus(command.NewStatus);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new OrderStatusDto(order.Id, order.Status);
    }
}
