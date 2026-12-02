using FrituurApp.Inventory.Domain.Items;
using FrituurApp.Inventory.Domain.Items.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FrituurApp.Inventory.Infrastructure.Persistence.EntityFramework.Configuration.Domain;

public sealed class ItemConfiguration : IEntityTypeConfiguration<Item>
{
    public void Configure(EntityTypeBuilder<Item> builder)
    {
        builder.ToTable("Item");

        builder.HasKey(i=>i.Id);

        builder.OwnsOne(x => x.ItemInformation, info =>
        {
            info.ToJson();

            info.OwnsOne(x => x.Name);
            info.OwnsOne(x => x.Description);
            info.OwnsOne(x => x.Ingrediants);
        });

        builder.Property(x => x.Price)
            .HasConversion(
                x => x.Amount,
                x => new Price(x)
            );

        builder.Property(x => x.StockQuantity)
            .HasConversion(
                x => x.Amount,
                x => new StockQuantity(x)
            );

        builder.Property(x => x.MinimumStockQuantity)
            .HasConversion(
                x => x.Amount,
                x => new MinimumStockQuantity(x)
            );

        builder.Property(x => x.IsAvailable)
            .IsRequired();

        // Allergens
        builder.OwnsMany(x => x.Allergens, allergen =>
        {
            allergen.ToJson();
            allergen.Property(x => x.AllergenChoice.ToString());
        });
    }
}