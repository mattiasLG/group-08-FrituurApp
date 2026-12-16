using FrituurApp.Orders.Domain.Orders.DomainExceptions;
using FrituurApp.Orders.Domain.Orders.Events;
using FrituurApp.Orders.Domain.Orders.ValueObjects;
using FrituurApp.Shared.Domain;
using FrituurApp.Shared.Domain.ValueObjects;

namespace FrituurApp.Orders.Domain.Orders;

public readonly record struct OrderId(Guid Value) : IEntityId;

public sealed class Order : AggregateRoot<OrderId>
{
    public List<OrderItem> Items { get; private set; }

    public Price TotalCost { get; private set; }

    public CustomerInformation Customer { get; private set; }

    public OrderDetails Details { get; private set; }

    public OrderStatus Status { get; private set; }

    private Order(
        OrderId id,
        List<OrderItem> items,
        CustomerInformation customer,
        OrderDetails details) : base(id)
    {
        Customer = customer;
        Details = details;

        Items = items;

        TotalCost = CalculateTotalCost();
        Status = OrderStatus.Pending();
    }

    // Creates a new order
    public static Order Create(
        List<OrderItem> items,
        CustomerInformation customer,
        OrderDetails details)
    {
        ArgumentNullException.ThrowIfNull(items);
        ArgumentNullException.ThrowIfNull(customer);
        ArgumentNullException.ThrowIfNull(details);

        List<OrderItem> orderItems = [.. items];

        if (orderItems.Count == 0)
            throw new ArgumentException(
                "An order must contain at least one item.");

        if (orderItems.Any(item => item is null))
            throw new ArgumentException(
                "Order items cannot contain null.");

        Order order = new Order(
            EntityId.New<OrderId>(),
            orderItems,
            customer,
            details);

        order.RaiseDomainEvent(new OrderCreatedEvent(
            order.Id,
            order.Items,
            order.Customer,
            order.Details
        ));

        return order;
    }

    // Calculates the total cost of all items
    private Price CalculateTotalCost()
    {
        decimal total = Items.Sum(item => item.LineTotal.Amount);

        return Price.Create(total);
    }

    // Changes the order status
    public void TransitionOrderStatus(OrderStatus newStatus)
    {
        OrderAsserts.EnsureOrderTransitionIsValid(Status, newStatus);

        Status = OrderStatus.New(newStatus.State);
    }

    // Completes the order and requests payment
    public void CompleteOrder()
    {
        TransitionOrderStatus(OrderStatus.Done());

        RaiseDomainEvent(new PaymentRequestedEvent(
            Id,
            TotalCost.Amount
        ));
    }

    public void Update(
    List<OrderItem>? items,
    CustomerInformation? customer,
    OrderDetails? details)
    {
        if (items is not null)
            Items = items.ToList();

        if (customer is not null)
            Customer = customer;

        if (details is not null)
            Details = details;

        TotalCost = CalculateTotalCost();
    }

    public override void ValidateState()
    {
        BaseDomainAsserts.EnsureListNotEmpty<InvalidOrderItemListException, OrderItem>(Items);
        BaseDomainAsserts.EnsureNotEmpty<InvalidOrderTotalPriceException>(TotalCost);
        BaseDomainAsserts.EnsureNotEmpty<InvalidOrderDetailsException>(Details);
        BaseDomainAsserts.EnsureNotEmpty<InvalidOrderCustomerException>(Customer);
        BaseDomainAsserts.EnsureNotEmpty<InvalidOrderStatusException>(Status);

    }
}