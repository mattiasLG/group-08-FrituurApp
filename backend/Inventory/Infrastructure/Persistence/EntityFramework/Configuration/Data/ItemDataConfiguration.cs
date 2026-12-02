using FrituurApp.Inventory.Application.Contracts.Data;
using FrituurApp.Inventory.Domain.Items.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FrituurApp.Inventory.Infrastructure.Persistence.EntityFramework.Configuration.Data;

public sealed class ItemDataConfiguration
    : IEntityTypeConfiguration<ItemData>
{
    public void Configure(EntityTypeBuilder<ItemData> builder)
    {
        builder.ToTable("Item");

        builder.HasKey(i => i.Id);

        builder.Property(i => i.Id)
            .ValueGeneratedNever();

        builder.Property(i => i.Name)
            .HasColumnType("json");

        builder.Property(i => i.Description)
            .HasColumnType("json");

        builder.Property(i => i.Ingredients)
            .HasColumnType("json");

        builder.Property(i => i.Price)
            .HasPrecision(18, 2);

        builder.Property(i => i.StockQuantity);

        builder.Property(i => i.MinimumStockQuantity);

        // Allergens
        builder.Property(i => i.Allergens)
            .HasColumnType("json");

        builder.Property(i => i.IsAvailable)
            .IsRequired();
    }
}