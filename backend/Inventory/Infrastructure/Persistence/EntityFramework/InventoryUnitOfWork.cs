using FrituurApp.Inventory.Application.Contracts.Ports;
using FrituurApp.Inventory.Domain.Items;
using FrituurApp.Inventory.Infrastructure.Persistence.EntityFramework.Configuration;
using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Repositories;

namespace FrituurApp.Inventory.Infrastructure.Persistence.EntityFramework;

public sealed class InventoryUnitOfWork : EfCoreUnitOfWork<InventoryDomainDbContext>, IInventoryUnitOfWork
{
    public InventoryUnitOfWork(InventoryDomainDbContext context, IItemRepository itemRepository) : base(context)
    {
        Register(itemRepository);
    }
}
