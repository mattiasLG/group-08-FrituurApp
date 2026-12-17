using FrituurApp.Shared.Domain.DomainEvents;

namespace FrituurApp.Payments.Domain.Events;

public abstract class PaymentDomainEvent(string eventName) : BaseDomainEvent(eventName, aggregateName: nameof(Payments), boundedContext: nameof(Payments), companyName: nameof(FrituurApp))
{
}