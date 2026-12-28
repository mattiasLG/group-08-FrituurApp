using FrituurApp.Orders.Domain.Orders.ValueObjects;
using FrituurApp.Shared.Domain;

namespace FrituurApp.Orders.Domain.Orders.DomainExceptions;

public static class OrderAsserts
{
    public static void EnsureOrderTransitionIsValid(
        OrderStatus orderStatus,
        OrderStatus newStatus)
    {
        if (orderStatus.State == newStatus.State ||
            orderStatus.State is OrderStatusState.Done or OrderStatusState.Cancelled ||
            !IsTransitionAllowed(orderStatus.State, newStatus.State))
        {
            throw new InvalidOrderStatusTransitionException(
                orderStatus.ToString(),
                newStatus.ToString()
            );
        }
    }

    private static bool IsTransitionAllowed(
        OrderStatusState current,
        OrderStatusState next)
    {
        return current switch
        {
            OrderStatusState.Pending =>
                next == OrderStatusState.PendingPayment,

            OrderStatusState.PendingPayment =>
                next == OrderStatusState.Paying,

            OrderStatusState.Paying =>
                next is OrderStatusState.Preparing or OrderStatusState.Cancelled,

            OrderStatusState.Preparing =>
                next is OrderStatusState.Done or OrderStatusState.Cancelled,

            _ => false
        };
    }
}

public static class OrderDetailsAsserts
{
    public static void EnsureOrderTypeIsValid(OrderType type)
    {
        if (!Enum.IsDefined(type))
        {
            throw new InvalidOrderTypeException(type.ToString());
        }
    }

    public static void EnsureRequestedPickupTimeIsValid(DateTime requestedPickupTime)
    {
        if (requestedPickupTime <= DateTime.Now)
        {
            throw new InvalidRequestedPickupTimeException();
        }
    }

    public static void EnsureDeliveryAddressIsValid(OrderType type, string deliveryAddress)
    {
        if (type == OrderType.Delivery && string.IsNullOrWhiteSpace(deliveryAddress))
        {
            throw new DeliveryAddressIsEmptyException();
        }
    }
}


public class OrderDomainException(string message) : DomainException(message)
{
}

public sealed class CustomerInformationNameIsEmpty : OrderDomainException
{
    public CustomerInformationNameIsEmpty() : base("CustomerInformation name is empty") { }
}

public sealed class InvalidOrderStatusException : OrderDomainException
{
    public InvalidOrderStatusException(string message) : base($"Invalid Orders status has been passed. {message} is not valid") { }
    public InvalidOrderStatusException() : base($"An Empty Order Status has been passed") { }
}

public sealed class InvalidOrderStatusTransitionException(string currentStatus, string newStatus) : OrderDomainException($"{currentStatus} to {newStatus} is a invalid transiotion")
{
}


public sealed class InvalidOrderTypeException(string type)
    : OrderDomainException($"Order type '{type}' is not valid")
{
}

public sealed class InvalidRequestedPickupTimeException()
    : OrderDomainException("Requested pickup time must be in the future")
{
}

public sealed class DeliveryAddressIsEmptyException()
    : OrderDomainException("Delivery address is empty")
{
}

public sealed class InvalidOrderItemQuantityException()
    : OrderDomainException("Order item quantity must be greater than zero")
{
}

public sealed class InvalidOrderItemListException()
    : OrderDomainException("Order item list is empty")
{
}

public sealed class InvalidOrderTotalPriceException()
    : OrderDomainException("Order item total price is empty")
{
}

public sealed class InvalidOrderDetailsException()
    : OrderDomainException("Order item total price is empty")
{
}

public sealed class InvalidOrderCustomerException()
    : OrderDomainException("Order item total price is empty")
{
}

