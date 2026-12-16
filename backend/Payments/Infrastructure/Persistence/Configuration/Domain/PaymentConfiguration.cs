using FrituurApp.Payments.Domain.Entities;
using FrituurApp.Payments.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FrituurApp.Payments.Infrastructure.Persistence.Configuration.Domain;

public sealed class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.ToTable("payments");
        builder.HasKey(payment => payment.Id);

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
            .HasConversion<PaymentAmountConverter>()
            .HasPrecision(10, 2)
            .IsRequired();

        builder.Ignore(payment => payment.CardNumber);
        builder.Ignore(payment => payment.Cvv);
        builder.Ignore(payment => payment.ExpiryDate);
        builder.Ignore(payment => payment.DomainEvents);
        builder.HasIndex(payment => payment.OrderId);
    }
}
