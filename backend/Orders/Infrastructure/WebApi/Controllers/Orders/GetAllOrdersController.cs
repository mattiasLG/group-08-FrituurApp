using FrituurApp.Orders.Application.Contracts.Data;
using FrituurApp.Orders.Application.Orders;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;

namespace FrituurApp.Orders.Infrastructure.WebApi.Controllers.Orders;

public static class GetAllOrdersController
{
    public static async Task<Ok<IReadOnlyList<OrderData>>> Invoke(
        [AsParameters] GetAllOrdersRequest request,
        CancellationToken cancellationToken
    )
    {
        IReadOnlyList<OrderData> orders = await request.UseCase.Execute(new GetAllOrdersInput(), cancellationToken);

        return TypedResults.Ok(orders);
    }
}
