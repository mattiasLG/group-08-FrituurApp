using FrituurApp.Orders.Application.DTOs;
using FrituurApp.Orders.Application.Ports;

namespace FrituurApp.Orders.Application.UseCases.GetAllOrders;

public sealed class GetAllOrdersUseCase(
    IOrdersUnitOfWork unitOfWork)
{
    public async Task<IReadOnlyList<OrderDetailsDto>> HandleAsync(
        CancellationToken cancellationToken = default)
    {
        var orders = await unitOfWork.GetOrdersAsync(
            cancellationToken);

        return orders
            .Select(OrderDetailsMapper.Map)
            .ToList();
    }
}
