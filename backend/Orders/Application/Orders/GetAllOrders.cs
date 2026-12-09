using FrituurApp.Orders.Application.Contracts.Data;
using FrituurApp.Orders.Application.Contracts.Ports;
using FrituurApp.Shared.Application.Contracts.Ports;

namespace FrituurApp.Orders.Application.Orders;

public sealed class GetAllOrders(
    IAllOrdersQuery allOrdersQuery
) : IUseCase<GetAllOrdersInput, IReadOnlyList<OrderData>>
{
    public Task<IReadOnlyList<OrderData>> Execute(GetAllOrdersInput input, CancellationToken cancellationToken = default)
    {
        return allOrdersQuery.Fetch(cancellationToken);
    }
}
