using FrituurApp.Shared.Domain;

namespace FrituurApp.Inventory.Domain.Items;

public interface IItemRepository : IRepository<Item, ItemId>
{
    public IReadOnlyList<Item> GetAllItems(IReadOnlyList<ItemId> ids);
}