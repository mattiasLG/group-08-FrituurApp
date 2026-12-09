using FrituurApp.Payments.Application.Contracts.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FrituurApp.Payments.Infrastructure.Persistence.EntityFramework.Configuration.Data;

/// <summary>Maps the read model onto "payments". Column names must match the migrations.</summary>
public sealed class PaymentDataConfiguration : IEntityTypeConfiguration<PaymentData>
{
    public void Configure(EntityTypeBuilder<PaymentData> builder)
    {
        builder.ToTable("payments");
        builder.HasKey(payment => payment.Id);

        builder.Property(payment => payment.Amount).HasPrecision(10, 2);
        builder.Property(payment => payment.Method).HasMaxLength(30);
        builder.Property(payment => payment.Status).HasMaxLength(30);
    }
}
