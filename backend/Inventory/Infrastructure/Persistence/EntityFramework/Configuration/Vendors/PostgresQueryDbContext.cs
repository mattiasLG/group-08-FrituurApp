using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Configuration;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace FrituurApp.Inventory.Infrastructure.Persistence.EntityFramework.Configuration.Vendors;

public sealed class PostgresQueryDbContext(
    IConfiguration configuration
) : InventoryQueryDbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseNpgsql(configuration.BuildConnectionString());
    }
}
