using FrituurApp.Shared.Application.Contracts.Ports;

using FrituurApp.Orders.Application.DTOs;
using FrituurApp.Orders.Application.Ports;
using FrituurApp.Shared.Exceptions;
namespace FrituurApp.Orders.Application.UseCases.GetOrderDetails;

public sealed class GetOrderDetailsUseCase(IOrderDetailsQuery query) : IUseCase<GetOrderDetailsQuery, OrderDetailsDto>
{
    public async Task<OrderDetailsDto> Execute(GetOrderDetailsQuery input, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);
        return await query.Fetch(input.OrderId, cancellationToken)
            ?? throw new NotFoundException($"Order '{input.OrderId}' was not found.");
    }
}
