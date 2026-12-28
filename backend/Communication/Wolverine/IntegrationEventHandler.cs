using FrituurApp.Shared.Domain.DomainEvents;
using Microsoft.Extensions.Logging;
using Wolverine;

public abstract class IntegrationEventHandler<TDomainEvent, TIntegrationEvent>(
    IMessageBus bus,
    ILogger logger)
    where TDomainEvent : IDomainEvent
    where TIntegrationEvent : class
{
    protected abstract TIntegrationEvent Map(TDomainEvent domainEvent);

    public async Task Handle(TDomainEvent domainEvent)
    {
        var integrationEvent = Map(domainEvent);

        logger.LogInformation(
            "Publishing {EventName}",
            typeof(TIntegrationEvent).Name
        );

        await bus.PublishAsync(integrationEvent);

        logger.LogInformation(
            "Successfully published {EventName}",
            typeof(TIntegrationEvent).Name
        );
    }
}