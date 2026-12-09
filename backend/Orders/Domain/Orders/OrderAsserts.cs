namespace FrituurApp.Orders.Domain.Orders;

public static class OrderAsserts
{
    public static void EnsureHasItems(IReadOnlyCollection<OrderItem> items)
    {
        if (items.Count == 0)
            throw new OrderDomainException("An order must contain at least one item.");

        if (items.Any(item => item is null))
            throw new OrderDomainException("Order items cannot contain null.");
    }

    public static void EnsureAllItemsAvailable(IEnumerable<OrderItem> items)
    {
        if (items.Any(item => !item.CheckAvailability()))
            throw new OrderDomainException("All items must be available to place an order.");
    }

    public static void EnsureValidStatusTransition(OrderStatus current, OrderStatus next)
    {
        bool validTransition = (current, next) switch
        {
            (OrderStatus.Pending, OrderStatus.Preparing) => true,
            (OrderStatus.Preparing, OrderStatus.Done) => true,
            (OrderStatus.Pending, OrderStatus.Cancelled) => true,
            _ => false
        };

        if (!validTransition)
            throw new OrderDomainException($"Cannot change order status from {current} to {next}.");
    }
}
