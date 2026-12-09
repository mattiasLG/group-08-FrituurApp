using Microsoft.Extensions.Logging;
using FrituurApp.Shared.Domain.DomainEvents;
using FrituurApp.Shared.Logging;

namespace FrituurApp.Shared.Infrastructure.Messaging.DomainEvents;

public sealed class DomainEventPublisher(
    IEnumerable<IDomainEventListener> listeners,
    ILogger<DomainEventPublisher> logger
) : IDomainEventPublisher
{
    private readonly List<IDomainEventListener> _listeners = listeners.ToList();
    public async Task Publish(IDomainEvent domainEvent)
    {
        string eventName = domainEvent.GetType().FullName ?? "UnknownDomainEvent";
        logger.LogPublishingDomainEvent(eventName);

        foreach (IDomainEventListener listener in _listeners)
            await listener.Listen(domainEvent);
    }

    public void Register(IDomainEventListener listener)
    {
        string listenerName = listener.GetType().FullName ?? "UnknownDomainEventListener";
        logger.LogRegisteringDomainEventListener(listenerName);

        _listeners.Add(listener);
    }
}
