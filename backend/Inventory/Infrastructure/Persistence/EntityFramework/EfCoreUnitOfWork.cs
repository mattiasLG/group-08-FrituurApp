using Microsoft.Extensions.Logging;
using FrituurApp.Inventory.Infrastructure.Persistence.EntityFramework.Configuration;
using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework;
using FrituurApp.Inventory.Application.Contracts.Ports;
using FrituurApp.Inventory.Domain.Items;

namespace FrituurApp.Inventory.Infrastructure.Persistence.EntityFramework;

public sealed class EntityFrameworkUoW
    : BaseEntityFrameworkUoW<InventoryDomainDbContext>,
      IInventoryUnitOfWork
{
    public EntityFrameworkUoW(
        InventoryDomainDbContext dbContext,
        ILogger<EntityFrameworkUoW> logger,
        IItemRepository itemRepository
    ) : base(dbContext, logger)
    {
        RegisterRepository(itemRepository);
    }
}