using FrituurApp.Inventory.Application.Contracts.Data;
using FrituurApp.Inventory.Application.Items;
using FrituurApp.Shared.Application.Contracts.Ports;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FrituurApp.Inventory.Infrastructure.WebApi.Controllers.Item;

public record GetAllItemsRequest(
    [FromServices] IUseCase<GetAllItemsInput, IReadOnlyList<ItemData>> UseCase
);

public static class GetAllItemsController
{
    public static async Task<Ok<IReadOnlyList<ItemData>>> Invoke(
        [AsParameters] GetAllItemsRequest request
    )
    {
        GetAllItemsInput input = new();

        IReadOnlyList<ItemData> items = await request.UseCase.Execute(input);

        return TypedResults.Ok(items);
    }
}