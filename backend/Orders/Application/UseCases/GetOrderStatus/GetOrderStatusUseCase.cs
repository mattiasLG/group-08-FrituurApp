using FrituurApp.Orders.Application.DTOs;
using FrituurApp.Orders.Domain.Repositories;

namespace FrituurApp.Orders.Application.UseCases.GetOrderStatus;

public sealed class GetOrderStatusUseCase(IOrderRepository orderRepository)
{
    public async Task<OrderStatusDto> HandleAsync(
        GetOrderStatusQuery query,
        CancellationToken cancellationToken = default)
    {
        var order = await orderRepository.GetByIdAsync(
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