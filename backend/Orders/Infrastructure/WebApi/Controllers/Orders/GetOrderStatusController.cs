using FrituurApp.Orders.Application.Contracts.Data;
using FrituurApp.Orders.Application.Orders;
using FrituurApp.Shared.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;

namespace FrituurApp.Orders.Infrastructure.WebApi.Controllers.Orders;

public static class GetOrderStatusController
{
    public static async Task<Ok<OrderStatusData>> Invoke(
        [AsParameters] GetOrderStatusRequest request,
        CancellationToken cancellationToken
    )
    {
        OrderStatusData status = (await request.UseCase.Execute(new GetOrderStatusInput(request.OrderId), cancellationToken))
            .OrElseThrow(() => new NotFoundException($"Order '{request.OrderId}' was not found."));

        return TypedResults.Ok(status);
    }
}
