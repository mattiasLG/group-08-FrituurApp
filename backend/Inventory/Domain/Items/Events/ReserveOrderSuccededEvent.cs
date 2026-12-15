using FrituurApp.Inventory.Domain.Items.Events;

namespace FrituurApp.Inventory.Domain.Items.Events;

public sealed class ReserveOrderSuccededEvent() : ItemDomainEvent(nameof(ReserveOrderSuccededEvent))
{
}