using System.Runtime.InteropServices;
using FrituurApp.Orders.Application.Orders;
using FrituurApp.Shared.Application.Contracts.Ports;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FrituurApp.Orders.Infrastructure.WebApi.Controllers.Order;

public record UpdateOrderRequest(
    [FromBody] UpdateOrderBody Body,
    [FromServices] IUseCase<UpdateOrderInput, Guid> UseCase,
    [FromRoute] Guid OrderId
);

public static class UpdateOrderController
{
    public static async Task<Results<NoContent, BadRequest>> Invoke(
        [AsParameters] UpdateOrderRequest request
    )
    {
        UpdateOrderInput input = new(
            request.OrderId,
            request.Body.Items is null
            ? null
            : [.. request.Body.Items.Select(x => new UpdateOrderItemInput(
                x.InventoryItemId,
                x.Price,
                x.Quantity
            ))],
            request.Body.CustomerName,
            request.Body.CustomerEmail,
            request.Body.OrderType,
            request.Body.RequestedPickupTime,
            request.Body.DeliveryAddress
        );
        await request.UseCase.Execute(input);

        return TypedResults.NoContent();
    }
}

public sealed record UpdateOrderBody(
    [Optional] IEnumerable<UpdateOrderItem>? Items,
    [Optional] string? CustomerName,
    [Optional] string? CustomerEmail,
    [Optional] string? OrderType,
    [Optional] DateTime? RequestedPickupTime,
    [Optional] string? DeliveryAddress
);

public sealed record UpdateOrderItem(
    Guid InventoryItemId,
    decimal Price,
    int Quantity
);