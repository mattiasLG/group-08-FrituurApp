using FrituurApp.Shared.Application.Contracts.Ports;

using FrituurApp.Orders.Application.DTOs;
using FrituurApp.Orders.Application.Ports;
namespace FrituurApp.Orders.Application.UseCases.GetAllOrders;

public sealed class GetAllOrdersUseCase(IOrdersQuery query) : IUseCase<GetAllOrdersQuery, IReadOnlyList<OrderDetailsDto>>
{
    public Task<IReadOnlyList<OrderDetailsDto>> Execute(GetAllOrdersQuery input, CancellationToken cancellationToken = default) =>
        query.Fetch(cancellationToken);
}
