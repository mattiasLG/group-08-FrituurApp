using FrituurApp.Orders.Domain.Orders.DomainExceptions;
using FrituurApp.Shared.Domain;
using FrituurApp.Shared.Domain.ValueObjects;

namespace FrituurApp.Orders.Domain.Orders;

public readonly record struct OrderItemId(Guid Value) : IEntityId;

public sealed class OrderItem:Entity<OrderItemId>
{
    public Guid InventoryItemId { get; private set; }

    public Price Price { get; private set; }

    public int Quantity { get; private set; }

    public Price LineTotal => Price.Create(Price.Amount * Quantity);

    private OrderItem(
        OrderItemId id,
        Guid inventoryItemId,
        Price price,
        int quantity
        ):base(id)
    {
        InventoryItemId = inventoryItemId;
        Price = price;
        Quantity = quantity;
    }

    public static OrderItem Create(
        Guid inventoryItemId,
        Price price,
        int quantity,
        OrderItemId? id = null
        )
    {
        OrderItem item = new(
            id ?? EntityId.New<OrderItemId>(),
            inventoryItemId,
            price,
            quantity
            );
        
        item.ValidateState();

        return item;
    }

    public override void ValidateState()
    {
        BaseDomainAsserts.EnsureNotNegative<InvalidOrderItemQuantityException>(Quantity);
    }
}