using FrituurApp.Shared.Domain.DomainEvents;

namespace FrituurApp.Inventory.Domain.Items.Events;

public abstract class ItemDomainEvent(string eventName) : BaseDomainEvent(eventName, aggregateName: nameof(Item), boundedContext: nameof(Inventory), companyName: nameof(FrituurApp))
{
}