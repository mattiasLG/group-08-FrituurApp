using System.Text.Json;
using FrituurApp.Inventory.Domain.Items;
using FrituurApp.Inventory.Domain.Items.ValueObjects;
using FrituurApp.Shared.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FrituurApp.Inventory.Infrastructure.Persistence.EntityFramework.Configuration.Domain;

public sealed class ItemConfiguration : IEntityTypeConfiguration<Item>
{
    public void Configure(EntityTypeBuilder<Item> builder)
    {
        builder.ToTable("Item");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasConversion(
                id => id.Value,
                guid => new ItemId(guid)
            );

        // Localized properties
        ConfigureLocalizedText(builder.Property(x => x.Name));
        ConfigureLocalizedText(builder.Property(x => x.Description));
        ConfigureLocalizedText(builder.Property(x => x.Ingredients));
        // Price
        builder.Property(x => x.Price)
            .HasConversion(
                x => x.Amount,
                x => new Price(x)
            );

        // Stock quantity
        builder.Property(x => x.StockQuantity)
            .HasConversion(
                x => x.Amount,
                x => new StockQuantity(x)
            );

        builder.Property(x => x.ReservedStockQuantity)
            .HasConversion(
                x => x.Amount,
                x => new StockQuantity(x)
            );

        // Minimum stock quantity
        builder.Property(x => x.MinimumStockQuantity)
            .HasConversion(
                x => x.Amount,
                x => new MinimumStockQuantity(x)
            );

        builder.Property(x => x.IsAvailable)
            .IsRequired();

        // Allergens
        builder.Property(x => x.Allergens)
            .HasConversion(
                allergens => JsonSerializer.Serialize(
                    allergens.Select(a => a.AllergenChoice.ToString()).ToList(),
                    (JsonSerializerOptions?)null
                ),
                json => JsonSerializer.Deserialize<List<string>>(
                    json,
                    (JsonSerializerOptions?)null
                )!
                .Select(Allergen.Create)
                .ToList()
            )
            .HasColumnType("jsonb");
    }

    private static PropertyBuilder<LocalizedText> ConfigureLocalizedText(
    PropertyBuilder<LocalizedText> property)
    {
        return property
            .HasConversion(
                value => JsonSerializer.Serialize(
                    value.Values.ToDictionary(
                        x => x.Key.ToString(),
                        x => x.Value
                    ),
                    (JsonSerializerOptions?)null
                ),
                json => LocalizedText.Create(
                    JsonSerializer.Deserialize<Dictionary<string, string>>(
                        json,
                        (JsonSerializerOptions?)null
                    )!
                )
            )
            .HasColumnType("jsonb");
    }
}
