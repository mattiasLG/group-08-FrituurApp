using Aornis;
using FrituurApp.Orders.Application.Contracts.Data;
using FrituurApp.Orders.Application.Contracts.Ports;
using FrituurApp.Shared.Application.Contracts.Ports;

namespace FrituurApp.Orders.Application.Orders;

public sealed class GetOrderDetails(
    IOrderByIdQuery orderByIdQuery
) : IUseCase<GetOrderDetailsInput, Optional<OrderData>>
{
    public Task<Optional<OrderData>> Execute(GetOrderDetailsInput input, CancellationToken cancellationToken = default)
    {
        return orderByIdQuery.Fetch(input.OrderId, cancellationToken);
    }
}
