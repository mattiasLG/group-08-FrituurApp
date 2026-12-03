using Microsoft.Extensions.Logging;
using FrituurApp.Inventory.Infrastructure.Persistence.EntityFramework.Configuration;
using FrituurApp.Shared.Domain;

namespace FrituurApp.Inventory.Infrastructure.Persistence.EntityFramework.Seeders;

public class DomainDbSeeder(InventoryDomainDbContext context, ILogger<DomainDbSeeder> _logger)
{
    public async Task Seed()
    {
        _logger.LogInformation("Seeding inventory data...");
        await context.SaveChangesAsync();
    }
}
