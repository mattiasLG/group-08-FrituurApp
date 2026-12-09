using FrituurApp.Orders.Application.Contracts.Data;
using FrituurApp.Orders.Application.Orders;
using FrituurApp.Shared.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;

namespace FrituurApp.Orders.Infrastructure.WebApi.Controllers.Orders;

public static class GetOrderDetailsController
{
    public static async Task<Ok<OrderData>> Invoke(
        [AsParameters] GetOrderDetailsRequest request,
        CancellationToken cancellationToken
    )
    {
        OrderData order = (await request.UseCase.Execute(new GetOrderDetailsInput(request.OrderId), cancellationToken))
            .OrElseThrow(() => new NotFoundException($"Order '{request.OrderId}' was not found."));

        return TypedResults.Ok(order);
    }
}
