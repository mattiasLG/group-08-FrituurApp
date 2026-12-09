using System.Reflection;
using FrituurApp.Orders.Domain.Orders;
using FrituurApp.Orders.Infrastructure.Persistence.EntityFramework.Configuration.Domain;
using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Configuration;
using Microsoft.EntityFrameworkCore;

namespace FrituurApp.Orders.Infrastructure.Persistence.EntityFramework.Configuration;

/// <summary>Write side of Orders: maps the <see cref="Order"/> aggregate. Owns the migrations.</summary>
public class OrdersDbContext(DbContextOptions<OrdersDbContext> options) : DomainDbContext(options)
{
    public DbSet<Order> Orders => Set<Order>();

    protected override Assembly DomainAssembly => typeof(Order).Assembly;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfiguration(new OrderConfiguration());
    }
}
