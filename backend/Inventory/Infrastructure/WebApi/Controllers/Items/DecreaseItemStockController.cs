using FrituurApp.Inventory.Application.Items;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;

namespace FrituurApp.Inventory.Infrastructure.WebApi.Controllers.Items;

public static class DecreaseItemStockController
{
    public static async Task<NoContent> Invoke(
        [AsParameters] DecreaseItemStockRequest request
    )
    {
        DecreaseItemStockInput input = new(
            request.ItemId,
            request.Body.Amount
        );

        await request.UseCase.Execute(input);

        return TypedResults.NoContent();
    }
}
