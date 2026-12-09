namespace FrituurApp.Shared.Domain.DomainEvents;

public interface IDomainEventPublisher
{
    Task Publish(IDomainEvent domainEvent);
    void Register(IDomainEventListener listener);
}
