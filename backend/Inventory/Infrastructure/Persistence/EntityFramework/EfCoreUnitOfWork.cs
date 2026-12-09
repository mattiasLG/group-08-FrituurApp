using Microsoft.Extensions.Logging;
using FrituurApp.Inventory.Infrastructure.Persistence.EntityFramework.Configuration;
using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework;

namespace FrituurApp.Inventory.Infrastructure.Persistence.EntityFramework;

public sealed class EntityFrameworkUoW(InventoryDomainDbContext dbContext, ILogger<EntityFrameworkUoW> logger) : BaseEntityFrameworkUoW<InventoryDomainDbContext>(dbContext, logger)
{
}