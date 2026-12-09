using FrituurApp.Orders.Application.DTOs;
using FrituurApp.Orders.Application.Ports;

namespace FrituurApp.Orders.Application.UseCases.GetOrderStatus;

public sealed class GetOrderStatusUseCase(IOrdersUnitOfWork unitOfWork)
{
    public async Task<OrderStatusDto> HandleAsync(
        GetOrderStatusQuery query,
        CancellationToken cancellationToken = default)
    {
        var order = await unitOfWork.GetOrderAsync(
            query.OrderId,
            cancellationToken);

        if (order is null)
        {
            throw new InvalidOperationException(
                $"Order with ID '{query.OrderId}' was not found.");
        }

        return new OrderStatusDto(order.Id, order.Status);
    }
}
