using FrituurApp.Orders.Domain.Orders.Events;
using FrituurApp.Orders.Domain.Orders.ValueObjects;
using FrituurApp.Shared.Domain;

namespace FrituurApp.Orders.Domain.Orders;

public sealed class Order : AggregateRoot<OrderId>
{
    private readonly List<OrderItem> _items = [];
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
        OrderId id,
        IEnumerable<OrderItem> items,
        CustomerInformation customer,
        OrderDetails details) : base(id)
    {
        Customer = customer;
        Details = details;
        _items.AddRange(items);
        TotalCost = CalculateTotalCost();
        Status = OrderStatus.Pending;
    }

    public static Order Create(
        IEnumerable<OrderItem> items,
        CustomerInformation customer,
        OrderDetails details)
    {
        ArgumentNullException.ThrowIfNull(items);
        ArgumentNullException.ThrowIfNull(customer);
        ArgumentNullException.ThrowIfNull(details);

        List<OrderItem> orderItems = items.ToList();

        OrderAsserts.EnsureHasItems(orderItems);
        OrderAsserts.EnsureAllItemsAvailable(orderItems);

        Order order = new(EntityId.New<OrderId>(), orderItems, customer, details);

        order.RaiseDomainEvent(new OrderCreated(order.Id));

        return order;
    }

    public void SetOrderStatus(OrderStatus newStatus)
    {
        if (Status == newStatus)
            return;

        OrderAsserts.EnsureValidStatusTransition(Status, newStatus);

        Status = newStatus;
    }

    /// <summary>Requests payment; the kitchen decides when preparation is complete.</summary>
    public void CompleteOrder()
    {
        if (Status != OrderStatus.Pending)
            throw new OrderDomainException("Only pending orders can be completed.");

        RaiseDomainEvent(new PaymentRequested(Id, TotalCost.Amount));
    }

    public override void ValidateState()
    {
        OrderAsserts.EnsureHasItems(_items);
        ArgumentNullException.ThrowIfNull(Customer);
        ArgumentNullException.ThrowIfNull(Details);
    }

    private Money CalculateTotalCost() => Money.Create(_items.Sum(item => item.LineTotal.Amount));
}
