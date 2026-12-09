using FrituurApp.Shared.Application.Contracts.Ports;

using FrituurApp.Orders.Application.DTOs;
using FrituurApp.Orders.Application.Ports;
using FrituurApp.Shared.Exceptions;
namespace FrituurApp.Orders.Application.UseCases.GetOrderStatus;

public sealed class GetOrderStatusUseCase(IOrderStatusQuery query) : IUseCase<GetOrderStatusQuery, OrderStatusDto>
{
    public async Task<OrderStatusDto> Execute(GetOrderStatusQuery input, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);
        return await query.Fetch(input.OrderId, cancellationToken)
            ?? throw new NotFoundException($"Order '{input.OrderId}' was not found.");
    }
}
