using FrituurApp.Orders.Application.Contracts.Data;
using FrituurApp.Orders.Application.Orders;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;

namespace FrituurApp.Orders.Infrastructure.WebApi.Controllers.Orders;

public static class UpdateOrderStatusController
{
    public static async Task<Ok<OrderStatusData>> Invoke(
        [AsParameters] UpdateOrderStatusRequest request,
        CancellationToken cancellationToken
    )
    {
        OrderStatusData status = await request.UseCase.Execute(
            new UpdateOrderStatusInput(request.OrderId, request.Body.NewStatus),
            cancellationToken);

        return TypedResults.Ok(status);
    }
}
