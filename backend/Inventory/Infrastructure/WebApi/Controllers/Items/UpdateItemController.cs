using FrituurApp.Inventory.Application.Items;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;

namespace FrituurApp.Inventory.Infrastructure.WebApi.Controllers.Items;

public static class UpdateItemController
{
    public static async Task<NoContent> Invoke(
        [AsParameters] UpdateItemRequest request
    )
    {
        UpdateItemInput input = new(
            request.ItemId,
            request.Body.Name,
            request.Body.Description,
            request.Body.Ingredients,
            request.Body.Price,
            request.Body.StockQuantity,
            request.Body.LowStockThreshold,
            request.Body.IsAvailable,
            request.Body.Allergens
        );

        await request.UseCase.Execute(input);

        return TypedResults.NoContent();
    }
}
