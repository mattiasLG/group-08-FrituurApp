using FrituurApp.Shared.Domain.DomainEvents;

namespace FrituurApp.Orders.Domain.Orders.Events;

public abstract class OrderDomainEvent(string eventName) : BaseDomainEvent(
    eventName: eventName,
    aggregateName: nameof(Order),
    boundedContext: "Orders"
);
