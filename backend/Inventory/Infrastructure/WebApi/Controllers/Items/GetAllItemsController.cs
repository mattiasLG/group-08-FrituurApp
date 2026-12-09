using FrituurApp.Inventory.Application.Contracts.Data;
using FrituurApp.Inventory.Application.Items;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;

namespace FrituurApp.Inventory.Infrastructure.WebApi.Controllers.Items;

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
