using FrituurApp.Inventory.Application.Contracts.Data;

namespace FrituurApp.Inventory.Application.Contracts.Ports;

public interface IAllItemsQuery
{
    Task<IReadOnlyList<ItemData>> Fetch(CancellationToken cancellationToken = default);
}
