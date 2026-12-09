using FrituurApp.Inventory.Application.Items;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;

namespace FrituurApp.Inventory.Infrastructure.WebApi.Controllers.Items;

public static class DeleteItemController
{
    public static async Task<NoContent> Invoke(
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
