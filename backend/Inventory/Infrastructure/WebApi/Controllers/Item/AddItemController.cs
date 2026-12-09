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

        return TypedResults.Created($"{id}");
    }
}

public record AddItemBody
(
    [Required] IReadOnlyDictionary<string, string> Name,
    [Required] IReadOnlyDictionary<string, string> Description,
    [Required] IReadOnlyDictionary<string, string> Ingredients,
    [Required] decimal Price,
    [Required] int StockQuantity,
    [Required] int LowStockThreshold,
    [Required] bool IsAvailable,
    [Required] IReadOnlyList<string> Allergens
);