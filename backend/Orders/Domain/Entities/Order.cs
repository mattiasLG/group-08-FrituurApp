using FrituurApp.Orders.Domain.Enums;
using FrituurApp.Orders.Domain.Events;
using FrituurApp.Orders.Domain.ValueObjects;
using FrituurApp.Shared.Domain;

namespace FrituurApp.Orders.Domain.Entities;

public sealed class Order : AggregateRoot
{
    public Guid Id { get; private set; }

    private readonly List<OrderItem> _items = new();
    public IReadOnlyList<OrderItem> Items => _items.AsReadOnly();

    public Money TotalCost { get; private set; }

    public CustomerInformation Customer { get; private set; }

    public OrderDetails Details { get; private set; }

    public OrderStatus Status { get; private set; }

    // Required by EF Core
    private Order()
    {
        TotalCost = null!;
        Customer = null!;
        Details = null!;
    }

    private Order(
        Guid id,
        IEnumerable<OrderItem> items,
        CustomerInformation customer,
        OrderDetails details)
    {
        Id = id;
        Customer = customer;
        Details = details;

        _items.AddRange(items);

        TotalCost = CalculateTotalCost();
        Status = OrderStatus.Pending;
    }

    // Creates a new order
    public static Order Create(
        IEnumerable<OrderItem> items,
        CustomerInformation customer,
        OrderDetails details)
    {
        ArgumentNullException.ThrowIfNull(items);
        ArgumentNullException.ThrowIfNull(customer);
        ArgumentNullException.ThrowIfNull(details);

        var orderItems = items.ToList();

        if (orderItems.Count == 0)
            throw new ArgumentException(
                "An order must contain at least one item.");

        if (orderItems.Any(item => item is null))
            throw new ArgumentException(
                "Order items cannot contain null.");

        if (orderItems.Any(item => !item.CheckAvailability()))
            throw new InvalidOperationException(
                "All items must be available to place an order.");

        var order = new Order(
            Guid.NewGuid(),
            orderItems,
            customer,
            details);

        order.Raise(new OrderCreatedEvent(order.Id));

        return order;
    }

    // Calculates the total cost of all items
    private Money CalculateTotalCost()
    {
        var total = _items.Sum(item => item.LineTotal.Amount);

        return Money.Create(total);
    }

    // Changes the order status
    public void SetOrderStatus(OrderStatus newStatus)
    {
        if (Status == newStatus)
            return;

        bool validTransition = (Status, newStatus) switch
        {
            (OrderStatus.Pending, OrderStatus.Preparing) => true,
            (OrderStatus.Preparing, OrderStatus.Done) => true,
            (OrderStatus.Pending, OrderStatus.Cancelled) => true,

            _ => false
        };

        if (!validTransition)
            throw new InvalidOperationException(
                $"Cannot change order status from {Status} to {newStatus}.");

        Status = newStatus;
    }

    // Completes the order and requests payment
    public void CompleteOrder()
    {
        if (Status != OrderStatus.Pending)
            throw new InvalidOperationException(
                "Only pending orders can be completed.");

        Status = OrderStatus.Done;

        Raise(new PaymentRequestedEvent(
            Id,
            TotalCost.Amount));
    }
}
