using FrituurApp.Orders.Application.Contracts.Data;
using FrituurApp.Orders.Infrastructure.Persistence.EntityFramework.Configuration.Data;
using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Configuration;
using Microsoft.EntityFrameworkCore;

namespace FrituurApp.Orders.Infrastructure.Persistence.EntityFramework.Configuration;

/// <summary>Read side of Orders: maps <see cref="OrderData"/> onto the tables owned by <see cref="OrdersDbContext"/>.</summary>
public class OrdersQueryDbContext(DbContextOptions<OrdersQueryDbContext> options) : QueryDbContext(options)
{
    public DbSet<OrderData> Orders => Set<OrderData>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfiguration(new OrderDataConfiguration());
    }
}
