using FrituurApp.Shared.Domain.DomainEvents;

namespace FrituurApp.Payments.Domain.Payments.Events;

public abstract class PaymentDomainEvent(string eventName) : BaseDomainEvent(
    eventName: eventName,
    aggregateName: nameof(Payment),
    boundedContext: "Payments"
);
