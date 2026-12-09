using System.ComponentModel.DataAnnotations;
using FrituurApp.Inventory.Application.Items;
using FrituurApp.Shared.Application.Contracts.Ports;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FrituurApp.Inventory.Infrastructure.WebApi.Controllers;

public sealed record DecreaseItemStockRequest(
    [FromBody] DecreaseItemStockBody Body,
    [FromServices] IUseCase<DecreaseItemStockInput> UseCase,
    [FromRoute] Guid ItemId
);

public static class DecreaseItemStockController
{
    public static async Task<Results<NoContent, BadRequest>> Invoke(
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

public record DecreaseItemStockBody(
    [Required] int Amount
);

