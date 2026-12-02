using FrituurApp.Orders.Domain.Enums;

namespace FrituurApp.Orders.Domain.ValueObjects;

public sealed record OrderDetails
{
    public OrderType Type { get; }
    public DateTime? RequestedPickupTime { get; }
    public string? DeliveryAddress { get; }

    private OrderDetails(
        OrderType type,
        DateTime? requestedPickupTime,
        string? deliveryAddress)
    {
        Type = type;
        RequestedPickupTime = requestedPickupTime;
        DeliveryAddress = deliveryAddress;
    }

    public static OrderDetails CreatePickup(DateTime? pickupTime = null)
    {
        return new OrderDetails(OrderType.Pickup, pickupTime, null);
    }

    public static OrderDetails CreateDelivery(string deliveryAddress)
    {
        if (string.IsNullOrWhiteSpace(deliveryAddress))
            throw new ArgumentException("Delivery address is required.");

        return new OrderDetails(
            OrderType.Delivery,
            null,
            deliveryAddress.Trim()
        );
    }
}