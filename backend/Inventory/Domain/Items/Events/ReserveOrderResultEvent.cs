namespace FrituurApp.Inventory.Domain.Items.Events;

public sealed class ReserveOrderResultEvent(
    OrderId orderId,
    bool isSucceded
) : ItemDomainEvent(nameof(ReserveOrderResultEvent))
{
    public OrderId OrderId { get; } = orderId;
    public bool IsSucceded { get; } = isSucceded;
}