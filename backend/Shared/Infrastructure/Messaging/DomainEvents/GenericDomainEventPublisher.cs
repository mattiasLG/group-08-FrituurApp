using Microsoft.Extensions.Logging;
using FrituurApp.Shared.Domain.DomainEvents;
using FrituurApp.Shared.Logging;

namespace FrituurApp.Shared.Infrastructure.Messaging.DomainEvents;

public abstract class GenericDomainEventPublisher(
    IList<IDomainEventListener> listeners,
    ILogger<GenericDomainEventPublisher> logger
) : IDomainEventPublisher
{
    public async Task Publish(IDomainEvent domainEvent)
    {
        string eventName = domainEvent.GetType().FullName ?? "UnknownDomainEvent";
        logger.LogPublishingDomainEvent(eventName);

        IEnumerable<Task> dispatchedTasks = listeners.Select(listener =>
            listener.Listen(domainEvent));

        await Task.WhenAll(dispatchedTasks);
    }

    public void Register(IDomainEventListener listener)
    {
        string listenerName = listener.GetType().FullName ?? "UnknownDomainEventListener";
        logger.LogRegisteringDomainEventListener(listenerName);
            
        listeners.Add(listener);
    }
}
