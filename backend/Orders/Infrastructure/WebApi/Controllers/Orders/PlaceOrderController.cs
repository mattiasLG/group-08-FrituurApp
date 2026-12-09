using FrituurApp.Orders.Application.Orders;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;

namespace FrituurApp.Orders.Infrastructure.WebApi.Controllers.Orders;

public static class PlaceOrderController
{
    public static async Task<Created<PlaceOrderOutput>> Invoke(
        [AsParameters] PlaceOrderRequest request,
        CancellationToken cancellationToken
    )
    {
        PlaceOrderInput input = new(
            request.Body.CustomerName,
            request.Body.CustomerEmail,
            request.Body.OrderType,
            request.Body.DeliveryAddress,
            request.Body.RequestedPickupTime,
            [.. request.Body.Items.Select(line => new PlaceOrderLineInput(line.InventoryItemId, line.Quantity))]
        );

        PlaceOrderOutput output = await request.UseCase.Execute(input, cancellationToken);

        return TypedResults.Created($"/api/orders/{output.OrderId}", output);
    }
}
