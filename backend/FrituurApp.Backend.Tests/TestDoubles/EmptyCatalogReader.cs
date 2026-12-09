using FrituurApp.Orders.Application.Contracts.Data;
using FrituurApp.Orders.Application.Contracts.Ports;

namespace FrituurApp.Backend.Tests.TestDoubles;

internal sealed class EmptyCatalogReader : ICatalogReader
{
    public Task<IReadOnlyList<CatalogItemData>> All(CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<CatalogItemData>>([]);
}
