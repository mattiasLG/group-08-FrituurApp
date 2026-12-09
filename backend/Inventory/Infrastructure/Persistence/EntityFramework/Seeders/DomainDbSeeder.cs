using FrituurApp.Inventory.Infrastructure.Persistence.EntityFramework.Configuration;
using FrituurApp.Shared.Logging;
using Microsoft.Extensions.Logging;

namespace FrituurApp.Inventory.Infrastructure.Persistence.EntityFramework.Seeders;

public sealed class DomainDbSeeder(InventoryDomainDbContext context, ILogger<DomainDbSeeder> logger)
{
    public async Task Seed()
    {
        logger.LogSeedingInitialData();
        await context.SaveChangesAsync();
    }
}
