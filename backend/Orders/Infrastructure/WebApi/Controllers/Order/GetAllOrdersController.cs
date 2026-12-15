using Microsoft.AspNetCore.Mvc;
using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Orders.Application.Orders;
using FrituurApp.Orders.Application.Contracts.Data;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Http;

namespace FrituurApp.Orders.Infrastructure.WebApi.Controllers.Order;

public record GetAllOrdersRequest(
    [FromServices] IUseCase<GetAllOrdersInput, IReadOnlyList<OrderData>> UseCase
);
public static class GetAllOrdersController
{
    public static async Task<Ok<IReadOnlyList<OrderData>>> Invoke(
        [AsParameters] GetAllOrdersRequest request
    )
    {
        GetAllOrdersInput input = new();

        IReadOnlyList<OrderData> orders = await request.UseCase.Execute(input);

        return TypedResults.Ok(orders);
    }
}
