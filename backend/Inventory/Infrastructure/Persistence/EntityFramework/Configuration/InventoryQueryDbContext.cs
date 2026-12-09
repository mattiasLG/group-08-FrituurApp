using FrituurApp.Inventory.Application.Contracts.Data;
using FrituurApp.Inventory.Infrastructure.Persistence.EntityFramework.Configuration.Data;
using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Configuration;
using Microsoft.EntityFrameworkCore;

namespace FrituurApp.Inventory.Infrastructure.Persistence.EntityFramework.Configuration;

public abstract class InventoryQueryDbContext : QueryDbContext
{
    public DbSet<ItemData> Item { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new ItemDataConfiguration());
        base.OnModelCreating(modelBuilder);
    }
}
