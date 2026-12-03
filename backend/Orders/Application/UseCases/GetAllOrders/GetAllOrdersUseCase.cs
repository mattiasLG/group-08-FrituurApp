using FrituurApp.Orders.Application.DTOs;
using FrituurApp.Orders.Domain.Repositories;

namespace FrituurApp.Orders.Application.UseCases.GetAllOrders;

public sealed class GetAllOrdersUseCase(
    IOrderRepository orderRepository)
{
    public async Task<IReadOnlyList<OrderDetailsDto>> HandleAsync(
        CancellationToken cancellationToken = default)
    {
        var orders = await orderRepository.GetAllAsync(
            cancellationToken);

        return orders
            .Select(OrderDetailsMapper.Map)
            .ToList();
    }
}