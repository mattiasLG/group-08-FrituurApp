using System.Reflection;
using FrituurApp.Inventory.Domain.Items;
using FrituurApp.Inventory.Infrastructure.Persistence.EntityFramework.Configuration.Domain;
using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Configuration;
using Microsoft.EntityFrameworkCore;

namespace FrituurApp.Inventory.Infrastructure.Persistence.EntityFramework.Configuration;

public abstract class InventoryDomainDbContext : DomainDbContext
{
    public DbSet<Item> Item { get; set; }

    protected override Assembly DomainAssembly => typeof(Item).Assembly;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new ItemConfiguration());
        base.OnModelCreating(modelBuilder);
    }
}
