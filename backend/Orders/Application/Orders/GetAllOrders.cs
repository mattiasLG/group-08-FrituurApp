using FrituurApp.Orders.Application.Contracts.Data;
using FrituurApp.Orders.Application.Contracts.Ports;
using FrituurApp.Shared.Application.Contracts.Ports;

namespace FrituurApp.Orders.Application.Orders;

public sealed record GetAllOrdersInput();

public sealed class GetAllOrders(
    IGetAllOrders getAllOrders
) : IUseCase<GetAllOrdersInput, IReadOnlyList<OrderData>>
{
    public Task<IReadOnlyList<OrderData>> Execute(GetAllOrdersInput input)
    {
        return getAllOrders.Fetch();
    }
}