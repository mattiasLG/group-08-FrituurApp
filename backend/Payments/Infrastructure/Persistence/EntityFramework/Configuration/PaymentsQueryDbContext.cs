using FrituurApp.Payments.Application.Contracts.Data;
using FrituurApp.Payments.Infrastructure.Persistence.EntityFramework.Configuration.Data;
using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Configuration;
using Microsoft.EntityFrameworkCore;

namespace FrituurApp.Payments.Infrastructure.Persistence.EntityFramework.Configuration;

/// <summary>Read side of Payments: maps <see cref="PaymentData"/> onto the table owned by <see cref="PaymentsDbContext"/>.</summary>
public sealed class PaymentsQueryDbContext(DbContextOptions<PaymentsQueryDbContext> options) : QueryDbContext(options)
{
    public DbSet<PaymentData> Payments => Set<PaymentData>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(PaymentsDbContext.Schema);
        modelBuilder.ApplyConfiguration(new PaymentDataConfiguration());
    }
}
