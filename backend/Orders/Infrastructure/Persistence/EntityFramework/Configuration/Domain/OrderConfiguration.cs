using System.Text.Json;
using FrituurApp.Orders.Domain.Orders;
using FrituurApp.Orders.Domain.Orders.ValueObjects;
using FrituurApp.Shared.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FrituurApp.Orders.Infrastructure.Persistence.EntityFramework.Configuration.Domain;

public sealed class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("Order");

        builder.HasKey(x => x.Id);

        // Order ID
        builder.Property(x => x.Id)
            .HasConversion(
                id => id.Value,
                guid => new OrderId(guid)
            );

        // Order items
        builder.Property(x => x.Items)
            .HasConversion(
                items => JsonSerializer.Serialize(
                    items.Select(item => new
                    {
                        Id = item.Id.Value,
                        InventoryItemId = item.InventoryItemId,
                        Price = item.Price.Amount,
                        Quantity = item.Quantity,
                        LineTotal = item.LineTotal.Amount
                    }).ToList(),
                    (JsonSerializerOptions?)null
                ),
                json => JsonSerializer.Deserialize<List<OrderItemData>>(
                    json,
                    (JsonSerializerOptions?)null
                )!
                .Select(item => OrderItem.Create(
                    item.InventoryItemId,
                    Price.Create(item.Price),
                    item.Quantity
                ))
                .ToList()
            )
            .HasColumnType("jsonb");

        // Total cost
        builder.Property(x => x.TotalCost)
            .HasConversion(
                price => price.Amount,
                amount => Price.Create(amount)
            )
            .HasPrecision(18, 2);

        // Customer information
        builder.Property(x => x.Customer)
            .HasConversion(
                customer => JsonSerializer.Serialize(
                    new
                    {
                        customer.Name,
                        customer.Email
                    },
                    (JsonSerializerOptions?)null
                ),
                json => DeserializeCustomer(json)
            )
            .HasColumnType("jsonb");

        // Order details
        builder.Property(x => x.Details)
            .HasConversion(
                details => JsonSerializer.Serialize(
                    new
                    {
                        Type = details.Type.ToString(),
                        details.RequestedPickupTime,
                        details.DeliveryAddress
                    },
                    (JsonSerializerOptions?)null
                ),
                json => DeserializeOrderDetails(json)
            )
            .HasColumnType("jsonb");

        // Order status
        builder.Property(x => x.Status)
            .HasConversion(
                status => status.State.ToString(),
                state => OrderStatus.New(state)
            );
    }

    // Serialization models
    private sealed record OrderItemData(
        Guid InventoryItemId,
        decimal Price,
        int Quantity
    );

    private sealed record CustomerInformationData(
        string Name,
        string Email
    );

    private sealed record OrderDetailsData(
        string Type,
        DateTime RequestedPickupTime,
        string DeliveryAddress
    );

    private static CustomerInformation DeserializeCustomer(string json)
    {
        var customer = JsonSerializer.Deserialize<CustomerInformationData>(
            json,
            (JsonSerializerOptions?)null
        )!;

        return CustomerInformation.Create(
            customer.Name,
            customer.Email
        );
    }

    private static OrderDetails DeserializeOrderDetails(string json)
    {
        var details = JsonSerializer.Deserialize<OrderDetailsData>(
            json,
            (JsonSerializerOptions?)null
        )!;

        return OrderDetails.Create(
            details.Type,
            details.RequestedPickupTime,
            details.DeliveryAddress
        );
    }
}
