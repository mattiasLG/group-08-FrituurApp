using System.Reflection;
using FrituurApp.Payments.Domain.Payments;
using FrituurApp.Payments.Infrastructure.Persistence.EntityFramework.Configuration.Domain;
using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Configuration;
using Microsoft.EntityFrameworkCore;

namespace FrituurApp.Payments.Infrastructure.Persistence.EntityFramework.Configuration;

/// <summary>Write side of Payments: maps the <see cref="Payment"/> aggregate. Owns the migrations.</summary>
public sealed class PaymentsDbContext(DbContextOptions<PaymentsDbContext> options) : DomainDbContext(options)
{
    public const string Schema = "payments";

    public DbSet<Payment> Payments => Set<Payment>();

    protected override Assembly DomainAssembly => typeof(Payment).Assembly;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);
        modelBuilder.ApplyConfiguration(new PaymentConfiguration());
    }
}
