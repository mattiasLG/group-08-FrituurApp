using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices;
using FrituurApp.Inventory.Application.Items;
using FrituurApp.Shared.Application.Contracts.Ports;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FrituurApp.Inventory.Infrastructure.WebApi.Controllers.Item;

public record UpdateItemRequest
(
    [FromBody] UpdateItemBody Body,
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
            new UpdateItemEnglish(
                request.Body.English.Name,
                request.Body.English.Description,
                request.Body.English.Ingredients
            ),
            new UpdateItemDutch(
                request.Body.Dutch.Name,
                request.Body.Dutch.Description,
                request.Body.Dutch.Ingredients
            ),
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
    [Optional] AddItemEnglishBody English,
    [Optional] AddItemDutchBody Dutch,
    [Optional] decimal? Price,
    [Optional] int? StockQuantity,
    [Optional] int? LowStockThreshold,
    [Optional] bool? IsAvailable,
    [Optional] IReadOnlyList<string>? Allergens
);

public record UpdateItemEnglishBody(
    [Required] string Name,
    [Required] string Description,
    [Required] string Ingredients
);

public record UpdateItemDutchBody(
    [Required] string Name,
    [Required] string Description,
    [Required] string Ingredients
);