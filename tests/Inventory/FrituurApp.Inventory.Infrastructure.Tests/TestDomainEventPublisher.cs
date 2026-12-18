using FrituurApp.Shared.Domain.DomainEvents;

namespace FrituurApp.Inventory.Infrastructure.Tests;

public sealed class TestDomainEventPublisher : IDomainEventPublisher
{
    public Task Publish(IDomainEvent domainEvent)
    {
        return Task.CompletedTask;
    }

    public void Register(IDomainEventListener listener)
    {
    }
}