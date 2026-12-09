using Microsoft.EntityFrameworkCore;
using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Configuration;
using FrituurApp.Orders.Domain.Orders;
using FrituurApp.Orders.Infrastructure.Persistence.EntityFramework.Configuration.Domain;

namespace FrituurApp.Orders.Infrastructure.Persistence.EntityFramework.Configuration;

public abstract class OrderDomainDbContext : DomainDbContext
{    
    public DbSet<Order> Order { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new OrderConfiguration());
        base.OnModelCreating(modelBuilder);
    }

}
