using FrituurApp.Orders.Application.Contracts.Data;
using FrituurApp.Orders.Infrastructure.Persistence.EntityFramework.Configuration.Data;
using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Configuration;
using Microsoft.EntityFrameworkCore;

namespace FrituurApp.Orders.Infrastructure.Persistence.EntityFramework.Configuration;

public abstract class OrderQueryDbContext : QueryDbContext
{
    public DbSet<OrderData> Item { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new OrderDataConfiguration());
        base.OnModelCreating(modelBuilder);
    }
}