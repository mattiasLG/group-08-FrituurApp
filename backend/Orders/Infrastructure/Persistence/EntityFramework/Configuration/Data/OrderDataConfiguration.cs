using FrituurApp.Orders.Application.Contracts.Data;
using FrituurApp.Orders.Infrastructure.Persistence.EntityFramework.Configuration.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FrituurApp.Orders.Infrastructure.Persistence.EntityFramework.Configuration.Data;

/// <summary>Maps the read model onto the "Orders" and "OrderItems" tables. Column names must match the migrations.</summary>
public sealed class OrderDataConfiguration : IEntityTypeConfiguration<OrderData>
{
    public void Configure(EntityTypeBuilder<OrderData> builder)
    {
        builder.ToTable("Orders");
        builder.HasKey(order => order.Id);

        builder.Property(order => order.Status).HasMaxLength(30);
        builder.Property(order => order.TotalCost).HasColumnName("TotalCost").HasPrecision(10, 2);
        builder.Property(order => order.CustomerName).HasColumnName("CustomerName").HasMaxLength(150);
        builder.Property(order => order.CustomerEmail).HasColumnName("CustomerEmail").HasMaxLength(254);
        builder.Property(order => order.Type).HasColumnName("OrderType").HasMaxLength(30);
        builder.Property(order => order.RequestedPickupTime).HasColumnName("RequestedPickupTime");
        builder.Property(order => order.DeliveryAddress).HasColumnName("DeliveryAddress").HasMaxLength(500);

        builder.OwnsMany(order => order.Items, item =>
        {
            item.ToTable("OrderItems");
            item.WithOwner().HasForeignKey("OrderId");
            item.Property<Guid>("Id");
            item.HasKey("Id");

            item.Property(value => value.InventoryItemId);
            item.Property(value => value.Quantity);
            item.Property(value => value.StockQuantity);
            item.Property(value => value.IsCatalogAvailable);
            item.Property(value => value.UnitPrice).HasColumnName("UnitPrice").HasPrecision(10, 2);

            item.Property(value => value.Name)
                .HasConversion(JsonColumnConverters.Translations, JsonColumnConverters.TranslationsComparer)
                .HasColumnType("jsonb");
            item.Property(value => value.Description)
                .HasConversion(JsonColumnConverters.Translations, JsonColumnConverters.TranslationsComparer)
                .HasColumnType("jsonb");
            item.Property(value => value.Ingredients)
                .HasConversion(JsonColumnConverters.Translations, JsonColumnConverters.TranslationsComparer)
                .HasColumnType("jsonb");
            item.Property(value => value.Allergens)
                .HasConversion(JsonColumnConverters.AllergenNames, JsonColumnConverters.NamesComparer)
                .HasColumnName("Allergens")
                .HasColumnType("jsonb");

            item.Ignore(value => value.LineTotal);
            item.Ignore(value => value.IsAvailable);
        });
    }
}
