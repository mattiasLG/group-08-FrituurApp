using FrituurApp.Shared.Domain.DomainEvents;

namespace FrituurApp.Shared.Application.Contracts.Ports;

public interface IPolicy<in TDomainEvent>
    where TDomainEvent : IDomainEvent
{
    Task Execute (TDomainEvent domainEvent);
}