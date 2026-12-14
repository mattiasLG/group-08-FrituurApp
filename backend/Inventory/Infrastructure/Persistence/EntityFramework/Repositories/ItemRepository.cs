using FrituurApp.Inventory.Domain.Items;
using FrituurApp.Inventory.Infrastructure.Persistence.EntityFramework.Configuration;
using Microsoft.EntityFrameworkCore;
using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Repositories;

namespace FrituurApp.Inventory.Infrastructure.Persistence.EntityFramework.Repositories;

public sealed class ItemRepository(InventoryDomainDbContext context) : EfCoreGenericRepository<Item, ItemId, InventoryDomainDbContext>(context), IItemRepository
{
    public async Task<IReadOnlyList<Item>> GetAllItemsAsync(IReadOnlyList<ItemId> ids)
    {
        return await _context
            .Set<Item>()
            .Where(item => ids.Contains(item.Id))
            .ToListAsync();
    }
}