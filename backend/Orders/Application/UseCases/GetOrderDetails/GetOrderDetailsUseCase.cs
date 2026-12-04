using FrituurApp.Orders.Application.DTOs;
using FrituurApp.Orders.Domain.Repositories;

namespace FrituurApp.Orders.Application.UseCases.GetOrderDetails;

public sealed class GetOrderDetailsUseCase(
    IOrderRepository orderRepository)
{
    public async Task<OrderDetailsDto> HandleAsync(
        GetOrderDetailsQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        var order = await orderRepository.GetByIdAsync(
            query.OrderId,
            cancellationToken);

        if (order is null)
        {
            throw new InvalidOperationException(
                $"Order with ID '{query.OrderId}' was not found.");
        }

        return OrderDetailsMapper.Map(order);
    }
}