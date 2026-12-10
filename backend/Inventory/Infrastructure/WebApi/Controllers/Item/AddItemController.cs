using System.ComponentModel.DataAnnotations;
using FrituurApp.Inventory.Application.Items;
using FrituurApp.Shared.Application.Contracts.Ports;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FrituurApp.Inventory.Infrastructure.WebApi.Controllers.Item;

public record AddItemRequest
(
    [FromBody] AddItemBody Body,
    [FromServices] IUseCase<AddItemInput, Guid> UseCase
);

public static class AddItemController
{
    public static async Task<Results<Created, BadRequest>> Invoke(
        [AsParameters] AddItemRequest request
    )
    {
        AddItemInput input = new(
            new AddItemEnglish(
                request.Body.English.Name,
                request.Body.English.Description,
                request.Body.English.Ingredients
            ),
            new AddItemDutch(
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

        Guid id = await request.UseCase.Execute(input);

        return TypedResults.Created($"{id}");
    }
}

public record AddItemBody
(
    [Required] AddItemEnglishBody English,
    [Required] AddItemDutchBody Dutch,
    [Required] decimal Price,
    [Required] int StockQuantity,
    [Required] int LowStockThreshold,
    [Required] bool IsAvailable,
    [Required] IReadOnlyList<string> Allergens
);

public record AddItemEnglishBody(
    [Required] string Name,
    [Required] string Description,
    [Required] string Ingredients
);

public record AddItemDutchBody(
    [Required] string Name,
    [Required] string Description,
    [Required] string Ingredients
);