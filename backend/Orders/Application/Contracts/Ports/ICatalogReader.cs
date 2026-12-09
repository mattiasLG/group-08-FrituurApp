using FrituurApp.Orders.Application.Contracts.Data;

namespace FrituurApp.Orders.Application.Contracts.Ports;

/// <summary>Port to the product catalog owned by the Inventory bounded context.</summary>
public interface ICatalogReader
{
    Task<IReadOnlyList<CatalogItemData>> All(CancellationToken cancellationToken = default);
}
