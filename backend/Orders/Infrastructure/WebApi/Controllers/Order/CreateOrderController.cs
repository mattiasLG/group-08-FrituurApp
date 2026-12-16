using System.ComponentModel.DataAnnotations;
using FrituurApp.Orders.Application.Orders;
using FrituurApp.Shared.Application.Contracts.Ports;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FrituurApp.Orders.Infrastructure.WebApi.Controllers.Order;


public record CreateOrderRequest(
    [FromBody] CreateOrderBody Body,
    [FromServices] IUseCase<CreateOrderInput, Guid> UseCase
);

public static class CreateOrderController
{
    public static async Task<Results<Created, BadRequest>> Invoke(
        [AsParameters] CreateOrderRequest request
    )
    {
        CreateOrderInput input = new(
            [.. request.Body.Items.Select(x=> new CreateOrderItemInput(
                x.InventoryItemId, x.Price, x.Quantity
            ))],
            request.Body.CustomerName,
            request.Body.CustomerEmail,
            request.Body.OrderType,
            request.Body.RequestedPickupTime,
            request.Body.DeliveryAddress
        );

        Guid id = await request.UseCase.Execute(input);

        return TypedResults.Created($"{id}");
    }
}

public record CreateOrderBody(
    [Required] IEnumerable<CreateOrderItem> Items,
    [Required] string CustomerName,
    [Required] string CustomerEmail,
    [Required] string OrderType,
    [Required] DateTime RequestedPickupTime,
    [Required] string DeliveryAddress
);

public sealed record CreateOrderItem(
    Guid InventoryItemId,
    decimal Price,
    int Quantity
);
