
using FrituurApp.Inventory.Domain.Items;
using FrituurApp.Inventory.Infrastructure.Persistence.EntityFramework.Configuration;
using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Repositories;

namespace FrituurApp.Inventory.Infrastructure.Persistence.EntityFramework.Repositories;

public sealed class ItemRepository(InventoryDomainDbContext context): EfCoreGenericRepository<Item, ItemId, InventoryDomainDbContext>(context), IItemRepository
{
    
}