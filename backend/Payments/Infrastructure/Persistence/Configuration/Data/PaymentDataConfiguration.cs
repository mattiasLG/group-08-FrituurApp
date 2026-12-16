using FrituurApp.Payments.Application.Contracts.Data;
using FrituurApp.Payments.Infrastructure.Persistence.Configuration;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FrituurApp.Payments.Infrastructure.Persistence.Configuration.Data;

public sealed class PaymentDataConfiguration : IEntityTypeConfiguration<PaymentData>
{
    public void Configure(EntityTypeBuilder<PaymentData> builder)
    {
        builder.ToTable("payments", PaymentsDomainDbContext.Schema);
        builder.HasKey(payment => payment.Id);

        builder.Property(payment => payment.Id)
            .ValueGeneratedNever();

        builder.Property(payment => payment.OrderId)
            .IsRequired();

        builder.Property(payment => payment.Method)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(payment => payment.Status)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(payment => payment.Amount)
            .HasPrecision(10, 2)
            .IsRequired();
    }
}
