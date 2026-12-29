using FrituurApp.Payments.Application.Contracts.Data;
using FrituurApp.Payments.Infrastructure.Persistence.EntityFramework.Configuration;
using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Configuration;
using Microsoft.EntityFrameworkCore;

namespace FrituurApp.Payments.Infrastructure.Persistence.Configuration;

public abstract class PaymentsQueryDbContext : QueryDbContext
{
    public DbSet<PaymentData> Payments => Set<PaymentData>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new PaymentDataConfiguration());
        base.OnModelCreating(modelBuilder);
    }
}
