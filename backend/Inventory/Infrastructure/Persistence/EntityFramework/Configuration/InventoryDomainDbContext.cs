using Microsoft.EntityFrameworkCore;
using FrituurApp.Inventory.Domain.Items;
using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Configuration;
using FrituurApp.Inventory.Infrastructure.Persistence.EntityFramework.Configuration.Domain;

namespace FrituurApp.Inventory.Infrastructure.Persistence.EntityFramework.Configuration;

public abstract class InventoryDomainDbContext : DomainDbContext
{    
    public DbSet<Item> Item { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new ItemConfiguration());
        base.OnModelCreating(modelBuilder);
    }

}
