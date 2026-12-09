
using System.Text.Json;
using FrituurApp.Orders.Domain.Entities;
using FrituurApp.Orders.Domain.Enums;
using FrituurApp.Orders.Domain.ValueObjects;
using FrituurApp.Orders.Infrastructure.Persistence.EntityFramework.Configurations.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace FrituurApp.Orders.Infrastructure.Persistence.EntityFramework.Configurations;

public sealed class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("Orders");

        builder.HasKey(order => order.Id);
        builder.Property(order => order.Id)
            .HasConversion(id => id.Value, value => new OrderId(value))
            .ValueGeneratedNever();

        builder.Property(order => order.Status)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Ignore(order => order.DomainEvents);

        builder.OwnsOne(order => order.TotalCost, money =>
        {
            money.Property(value => value.Amount)
                .HasColumnName("TotalCost")
                .HasPrecision(10, 2)
                .IsRequired();
        });

        builder.OwnsOne(order => order.Customer, customer =>
        {
            customer.Property(value => value.Name)
                .HasColumnName("CustomerName")
                .HasMaxLength(150)
                .IsRequired();

            customer.Property(value => value.Email)
                .HasColumnName("CustomerEmail")
                .HasMaxLength(254)
                .IsRequired();
        });

        builder.OwnsOne(order => order.Details, details =>
        {
            details.Property(value => value.Type)
                .HasColumnName("OrderType")
                .HasConversion<string>()
                .HasMaxLength(30)
                .IsRequired();

            details.Property(value => value.RequestedPickupTime)
                .HasColumnName("RequestedPickupTime");

            details.Property(value => value.DeliveryAddress)
                .HasColumnName("DeliveryAddress")
                .HasMaxLength(500);
        });

        builder.OwnsMany(order => order.Items, item =>
        {
            item.ToTable("OrderItems");

            item.WithOwner()
                .HasForeignKey("OrderId");

            item.Property<Guid>("Id");
            item.HasKey("Id");

            item.Property(value => value.InventoryItemId)
                .IsRequired();

            item.Property(value => value.Quantity)
                .IsRequired();

            item.Property(value => value.StockQuantity)
                .IsRequired();

            item.Property(value => value.IsCatalogAvailable)
                .IsRequired();

            item.Ignore(value => value.IsAvailable);
            item.Ignore(value => value.LineTotal);

            var localizedTextConverter = new LocalizedTextConverter();

            item.Property(value => value.Name)
                .HasConversion(localizedTextConverter)
                .HasColumnType("jsonb")
                .IsRequired();

            item.Property(value => value.Description)
                .HasConversion(localizedTextConverter)
                .HasColumnType("jsonb")
                .IsRequired();

            item.Property(value => value.Ingredients)
                .HasConversion(localizedTextConverter)
                .HasColumnType("jsonb")
                .IsRequired();

            item.OwnsOne(value => value.Price, price =>
            {
                price.Property(money => money.Amount)
                    .HasColumnName("UnitPrice")
                    .HasPrecision(10, 2)
                    .IsRequired();
            });

            var allergenConverter =
                new ValueConverter<HashSet<Allergen>, string>(
                    value => JsonSerializer.Serialize(value, (JsonSerializerOptions?)null),
                    json => JsonSerializer.Deserialize<HashSet<Allergen>>(
                        json,
                        (JsonSerializerOptions?)null) ?? new HashSet<Allergen>());

            var allergenComparer =
                new ValueComparer<HashSet<Allergen>>(
                    (first, second) => first!.SetEquals(second!),
                    value => value.Aggregate(
                        0,
                        (hash, allergen) => HashCode.Combine(hash, allergen)),
                    value => value.ToHashSet());

            item.Property<HashSet<Allergen>>("_allergens")
                .HasConversion(allergenConverter, allergenComparer)
                .HasColumnName("Allergens")
                .HasColumnType("jsonb")
                .IsRequired();
        });

        builder.Navigation(order => order.Items)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
