using FrituurApp.Payments.Domain.Entities;
using FrituurApp.Payments.Domain.Enums;
using FrituurApp.Payments.Domain.ValueObjects;
using FrituurApp.Payments.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FrituurApp.Payments.Infrastructure.Persistence.Configuration.Domain;

public sealed class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.ToTable("Payment");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasConversion(
                id => id.Value,
                guid => new PaymentId(guid)
            );

        // Order ID
        builder.Property(x => x.OrderId)
            .HasConversion(
                id => id.Value,
                guid => new OrderId(guid)
            )
            .IsRequired();

        // Payment amount
        builder.Property(x => x.Amount)
            .HasConversion(
                amount => amount.Value,
                value => PaymentAmount.Create(value)
            )
            .HasPrecision(18, 2)
            .IsRequired();

        // Payment method
        builder.Property(x => x.Method)
            .HasConversion(
                method => method == null
                    ? (PaymentMethodState?)null
                    : method.State,
                state => state == null
                    ? null
                    : PaymentMethod.New(state.Value)
            )
            .IsRequired(false);

        // Payment status
        builder.Property(x => x.Status)
            .HasConversion(
                status => status.State,
                state => PaymentStatus.New(state)
            )
            .IsRequired();

        // Provider reference
        builder.Property(x => x.ProviderReference)
            .HasConversion(
                reference => reference == null
                    ? null
                    : reference.Value,
                value => value == null
                    ? null
                    : PaymentReference.Create(value)
            )
            .HasMaxLength(255)
            .IsRequired(false);
    }
}