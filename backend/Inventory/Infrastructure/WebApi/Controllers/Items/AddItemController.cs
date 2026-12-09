using FrituurApp.Inventory.Application.Items;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;

namespace FrituurApp.Inventory.Infrastructure.WebApi.Controllers.Items;

public static class AddItemController
{
    public static async Task<Created> Invoke(
        [AsParameters] AddItemRequest request
    )
    {
        AddItemInput input = new(
            request.Body.Name,
            request.Body.Description,
            request.Body.Ingredients,
            request.Body.Price,
            request.Body.StockQuantity,
            request.Body.LowStockThreshold,
            request.Body.IsAvailable,
            request.Body.Allergens
        );

        Guid id = await request.UseCase.Execute(input);

        return TypedResults.Created($"/api/item-inventory/{id}");
    }
}
