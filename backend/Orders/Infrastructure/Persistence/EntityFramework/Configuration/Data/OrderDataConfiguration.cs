using System.Text.Json;
using FrituurApp.Orders.Application.Contracts.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FrituurApp.Orders.Infrastructure.Persistence.EntityFramework.Configuration.Data;

public sealed class OrderDataConfiguration
    : IEntityTypeConfiguration<OrderData>
{
    public void Configure(EntityTypeBuilder<OrderData> builder)
    {
        builder.ToTable("Order");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever();

        // Order items
        builder.Property(x => x.Items)
            .HasColumnType("jsonb")
            .HasConversion(
                v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                v => JsonSerializer.Deserialize<List<OrderItemData>>(
                    v, (JsonSerializerOptions?)null) ?? new()
            );

        // Total cost
        builder.Property(x => x.TotalCost)
            .HasPrecision(18, 2)
            .IsRequired();

        // Customer information
        builder.Property(x => x.Customer)
            .HasColumnType("jsonb")
            .HasConversion(
                v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                v => JsonSerializer.Deserialize<CustomerInformationData>(
                    v, (JsonSerializerOptions?)null)!
            );

        // Order details
        builder.Property(x => x.Details)
            .HasColumnType("jsonb")
            .HasConversion(
                v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                v => JsonSerializer.Deserialize<OrderDetailsData>(
                    v, (JsonSerializerOptions?)null)!
            );

        // Status
        builder.Property(x => x.Status)
            .IsRequired();
    }
}