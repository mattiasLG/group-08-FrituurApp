using FrituurApp.Orders.Domain.Orders.DomainExceptions;
using FrituurApp.Shared.Domain;

namespace FrituurApp.Orders.Domain.Orders.ValueObjects;

public enum OrderType
{
    Delivery = 1,
    Pickup = 2
}
public sealed record OrderDetails(OrderType Type, DateTime RequestedPickupTime, string DeliveryAddress) : ValueObject
{
    public static OrderDetails Create(string type, DateTime requestedPickupTime, string deliveryAddress)
    {

        return type switch
        {
            nameof(OrderType.Pickup) => Create(OrderType.Pickup, requestedPickupTime, deliveryAddress),
            nameof(OrderType.Delivery) => Create(OrderType.Delivery, requestedPickupTime, deliveryAddress),
            _ => throw new InvalidOrderTypeException(type),
        };
    }

    public static OrderDetails Create(OrderType type, DateTime requestedPickupTime, string deliveryAddress)
    {
        OrderDetailsAsserts.EnsureOrderTypeIsValid(type);
        OrderDetailsAsserts.EnsureRequestedPickupTimeIsValid(requestedPickupTime);
        OrderDetailsAsserts.EnsureDeliveryAddressIsValid(type, deliveryAddress);

        return new OrderDetails(type, requestedPickupTime, deliveryAddress);
    }
}