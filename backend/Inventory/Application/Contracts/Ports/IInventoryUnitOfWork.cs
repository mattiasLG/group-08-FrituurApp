using FrituurApp.Inventory.Domain.Items;
using FrituurApp.Shared.Application.Contracts.Ports;

namespace FrituurApp.Inventory.Application.Contracts.Ports;

public interface IInventoryUnitOfWork : IUnitOfWork
{
    Task<Item> GetItemAsync(ItemId id, CancellationToken cancellationToken = default);
    Task SaveItemAsync(Item item);
    Task RemoveItemAsync(Item item);
}
