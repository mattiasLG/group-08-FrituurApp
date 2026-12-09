using FrituurApp.Orders.Application.Contracts.Data;
using FrituurApp.Orders.Application.Contracts.Ports;
using FrituurApp.Shared.Application.Contracts.Ports;

namespace FrituurApp.Orders.Application.Catalog;

public sealed class GetCatalog(
    ICatalogReader catalogReader
) : IUseCase<GetCatalogInput, IReadOnlyList<CatalogItemData>>
{
    public Task<IReadOnlyList<CatalogItemData>> Execute(GetCatalogInput input, CancellationToken cancellationToken = default)
    {
        return catalogReader.All(cancellationToken);
    }
}
