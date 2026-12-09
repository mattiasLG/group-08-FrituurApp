using FrituurApp.Orders.Application.Catalog;
using FrituurApp.Orders.Application.Contracts.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;

namespace FrituurApp.Orders.Infrastructure.WebApi.Controllers.Catalog;

public static class GetCatalogController
{
    public static async Task<Ok<IReadOnlyList<CatalogItemData>>> Invoke(
        [AsParameters] GetCatalogRequest request,
        CancellationToken cancellationToken
    )
    {
        IReadOnlyList<CatalogItemData> catalog = await request.UseCase.Execute(new GetCatalogInput(), cancellationToken);

        return TypedResults.Ok(catalog);
    }
}
