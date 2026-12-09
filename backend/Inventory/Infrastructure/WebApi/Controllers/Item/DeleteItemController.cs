using FrituurApp.Inventory.Application.Items;
using FrituurApp.Inventory.Domain.Items;
using FrituurApp.Shared.Application.Contracts.Ports;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FrituurApp.Inventory.Infrastructure.WebApi.Controllers;

public record DeleteItemRequest(
    [FromServices] IUseCase<DeleteItemInput> UseCase,
    [FromRoute] Guid ItemId
);

public static class DeleteItemController
{
    public static async Task<Results<NoContent, BadRequest>> Invoke(
        [AsParameters] DeleteItemRequest request
    )
    {
        DeleteItemInput input = new(
            request.ItemId
        );

        await request.UseCase.Execute(input);

        return TypedResults.NoContent();
    }
}