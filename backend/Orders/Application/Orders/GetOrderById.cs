using FrituurApp.Orders.Application.Contracts.Data;
using FrituurApp.Orders.Application.Contracts.Ports;
using FrituurApp.Shared.Application.Contracts.Ports;

namespace FrituurApp.Orders.Application.Orders;

public sealed record GetOrderByIdInput(Guid OrderId);

public sealed class GetOrderById(
    IGetOrderById getOrderById
) : IUseCase<GetOrderByIdInput, OrderData>
{
    public Task<OrderData> Execute(GetOrderByIdInput input)
    {
        return getOrderById.Fetch(input.OrderId);
    }
}
