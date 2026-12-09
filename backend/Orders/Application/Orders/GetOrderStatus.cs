using Aornis;
using FrituurApp.Orders.Application.Contracts.Data;
using FrituurApp.Orders.Application.Contracts.Ports;
using FrituurApp.Shared.Application.Contracts.Ports;

namespace FrituurApp.Orders.Application.Orders;

public sealed class GetOrderStatus(
    IOrderStatusByIdQuery orderStatusByIdQuery
) : IUseCase<GetOrderStatusInput, Optional<OrderStatusData>>
{
    public Task<Optional<OrderStatusData>> Execute(GetOrderStatusInput input, CancellationToken cancellationToken = default)
    {
        return orderStatusByIdQuery.Fetch(input.OrderId, cancellationToken);
    }
}
