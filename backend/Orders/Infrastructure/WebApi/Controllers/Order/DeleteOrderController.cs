using FrituurApp.Orders.Application.Orders;
using FrituurApp.Shared.Application.Contracts.Ports;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FrituurApp.Orders.Infrastructure.WebApi.Controllers.Order;

public record DeleteOrderRequest(
    [FromServices] IUseCase<DeleteOrderInput> UseCase,
    [FromRoute] Guid OrderId
);

public static class DeleteOrderController
{
    public static async Task<Results<NoContent, BadRequest>> Invoke(
        [AsParameters] DeleteOrderRequest request
    )
    {
        DeleteOrderInput input = new(
            request.OrderId
        );

        await request.UseCase.Execute(input);

        return TypedResults.NoContent();
    }
}