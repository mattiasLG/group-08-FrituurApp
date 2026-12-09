using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Orders.Application.DTOs;
using FrituurApp.Orders.Application.Ports;

namespace FrituurApp.Orders.Application.UseCases.GetCatalog;

public sealed class GetCatalogUseCase(ICatalogReader catalogReader) : IUseCase<GetCatalogQuery, IReadOnlyList<CatalogItemDto>>
{
    public Task<IReadOnlyList<CatalogItemDto>> Execute(
        GetCatalogQuery query,
        CancellationToken cancellationToken = default)
    {
        return catalogReader.GetAllAsync(cancellationToken);
    }
}