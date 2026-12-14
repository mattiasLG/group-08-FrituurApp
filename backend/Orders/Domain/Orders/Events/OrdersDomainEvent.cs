using FrituurApp.Shared.Domain.DomainEvents;

namespace FrituurApp.Orders.Domain.Orders.Events;

public abstract class OrderDomainEvent(string eventName) : BaseDomainEvent(eventName, aggregateName: nameof(Order), boundedContext: nameof(Orders), companyName: nameof(FrituurApp))
{
}