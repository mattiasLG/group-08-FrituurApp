namespace FrituurApp.Shared.Domain.DomainEvents;

public interface IDomainEventListener
{
    Task Listen(IDomainEvent domainEvent);
}
