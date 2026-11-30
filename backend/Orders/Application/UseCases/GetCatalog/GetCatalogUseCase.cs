using FrituurApp.Orders.Application.DTOs;
using FrituurApp.Orders.Application.Ports;

namespace FrituurApp.Orders.Application.UseCases.GetCatalog;

public sealed class GetCatalogUseCase(ICatalogReader catalogReader)
{
    public Task<IReadOnlyList<CatalogItemDto>> HandleAsync(
        GetCatalogQuery query,
        CancellationToken cancellationToken = default)
    {
        return catalogReader.GetAllAsync(cancellationToken);
    }
}