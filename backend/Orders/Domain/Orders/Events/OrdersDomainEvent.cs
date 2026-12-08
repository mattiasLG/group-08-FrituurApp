using FrituurApp.Shared.Domain.DomainEvents;

namespace FrituurApp.Orders.Domain.Orders.Events;

public abstract class OrderDomainEvent : BaseDomainEvent
{
    protected OrderDomainEvent(string eventName)
     : base(eventName, aggregateName: nameof(Order), boundedContext: nameof(Movies), companyName: nameof(FrituurApp))
    {
        
    }
}