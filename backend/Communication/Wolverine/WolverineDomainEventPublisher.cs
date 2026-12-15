using FrituurApp.Shared.Domain.DomainEvents;
using Wolverine;

namespace FrituurApp.Communication.Wolverine;

public sealed class WolverineDomainEventPublisher(
    IMessageBus bus
) : IDomainEventPublisher
{
    public Task Publish(IDomainEvent domainEvent)
    {
        return bus.InvokeAsync(domainEvent);
    }

    public void Register(IDomainEventListener listener)
    {
        throw new NotImplementedException();
    }
}