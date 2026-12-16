using FrituurApp.Orders.Application.Contracts.Data;
using FrituurApp.Orders.Application.Orders;
using FrituurApp.Shared.Application.Contracts.Ports;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FrituurApp.Orders.Infrastructure.WebApi.Controllers.Order;

public record GetOderByIdRequest(
    [FromServices] IUseCase<GetOrderByIdInput, OrderData> UseCase,
    [FromRoute] Guid OrderId
);
public static class GetOrderByIdController
{
    public static async Task<Ok<OrderData>> Invoke(
        [AsParameters] GetOderByIdRequest request
    )
    {
        GetOrderByIdInput input = new(
            request.OrderId
        );

        OrderData orders = await request.UseCase.Execute(input);

        return TypedResults.Ok(orders);
    }
}