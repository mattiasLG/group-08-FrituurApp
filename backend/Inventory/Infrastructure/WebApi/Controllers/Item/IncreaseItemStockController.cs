using System.ComponentModel.DataAnnotations;
using FrituurApp.Inventory.Application.Items;
using FrituurApp.Shared.Application.Contracts.Ports;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FrituurApp.Inventory.Infrastructure.WebApi.Controllers;

public sealed record IncreaseItemStockRequest(
    [FromBody] IncreaseItemStockBody Body,
    [FromServices] IUseCase<IncreaseItemStockInput> UseCase,
    [FromRoute] Guid ItemId
);

public static class IncreaseItemStockController
{
    public static async Task<Results<NoContent, BadRequest>> Invoke(
        [AsParameters] IncreaseItemStockRequest request
    )
    {
        IncreaseItemStockInput input = new(
            request.ItemId,
            request.Body.Amount
        );

        await request.UseCase.Execute(input);

        return TypedResults.NoContent();
    }
}

public record IncreaseItemStockBody(
    [Required] int Amount
);

