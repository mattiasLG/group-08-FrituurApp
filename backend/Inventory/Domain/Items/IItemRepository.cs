using FrituurApp.Shared.Domain;

namespace FrituurApp.Inventory.Domain.Items;

public interface IItemRepository : IRepository<Item, ItemId>
{
    public Task<IReadOnlyList<Item>> GetAllItemsAsync(IReadOnlyList<ItemId> ids);
}