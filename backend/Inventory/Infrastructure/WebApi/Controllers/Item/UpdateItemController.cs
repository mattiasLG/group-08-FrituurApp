using System.Runtime.InteropServices;
using FrituurApp.Inventory.Application.Items;
using FrituurApp.Shared.Application.Contracts.Ports;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FrituurApp.Inventory.Infrastructure.WebApi.Controllers.Item;

public record UpdateItemRequest
(
    [FromBody] AddItemBody Body,
    [FromServices] IUseCase<UpdateItemInput, Guid> UseCase,
    [FromRoute] Guid ItemId
);

public static class UpdateItemController
{
    public static async Task<Results<NoContent, BadRequest>> Invoke(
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

public record UpdateItemBody
(
    [Optional] IReadOnlyDictionary<string, string>? Name,
    [Optional] IReadOnlyDictionary<string, string>? Description,
    [Optional] IReadOnlyDictionary<string, string>? Ingredients,
    [Optional] decimal? Price,
    [Optional] int? StockQuantity,
    [Optional] int? LowStockThreshold,
    [Optional] bool? IsAvailable,
    [Optional] IReadOnlyList<string>? Allergens
);