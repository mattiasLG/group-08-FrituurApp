using FrituurApp.Inventory.Application.Contracts.Data;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace FrituurApp.Inventory.Infrastructure.Persistence.EntityFramework.Configuration.Data;

public sealed class ItemDataConfiguration
    : IEntityTypeConfiguration<ItemData>
{
    public void Configure(EntityTypeBuilder<ItemData> builder)
    {
        builder.ToTable("Item");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever();

        // Localized text dictionaries
        builder.Property(x => x.Name)
            .HasColumnType("jsonb")
            .HasConversion(
                v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                v => JsonSerializer.Deserialize<Dictionary<string, string>>(
                    v, (JsonSerializerOptions?)null) ?? new()
            );

        builder.Property(x => x.Description)
            .HasColumnType("jsonb")
            .HasConversion(
                v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                v => JsonSerializer.Deserialize<Dictionary<string, string>>(
                    v, (JsonSerializerOptions?)null) ?? new()
            );

        builder.Property(x => x.Ingredients)
            .HasColumnType("jsonb")
            .HasConversion(
                v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                v => JsonSerializer.Deserialize<Dictionary<string, string>>(
                    v, (JsonSerializerOptions?)null) ?? new()
            );

        // Price
        builder.Property(x => x.Price)
            .HasPrecision(18, 2);

        builder.Property(x => x.StockQuantity)
            .IsRequired();
        
        builder.Property(x => x.ReservedStockQuantity)
            .IsRequired();

        builder.Property(x => x.MinimumStockQuantity)
            .IsRequired();

        // Allergens
        builder.Property(x => x.Allergens)
            .HasColumnType("jsonb")
            .HasConversion(
                v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                v => JsonSerializer.Deserialize<List<string>>(
                    v, (JsonSerializerOptions?)null) ?? new()
            );

        builder.Property(x => x.IsAvailable)
            .IsRequired();
    }
}
