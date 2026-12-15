using FrituurApp.Communication.Wolverine.Events.Orders;
using FrituurApp.Orders.Domain.Orders.Events;
using Microsoft.Extensions.Logging;
using Wolverine;

namespace FrituurApp.Orders.Infrastructure.Messaging.IntegrationEvents.Publishers;

public sealed class PublishOrderCreatedHandler
{
    public static async Task Handle(
        OrderCreatedEvent domainEvent,
        IMessageBus bus,
        ILogger<PublishOrderCreatedHandler> logger)
    {
        logger.LogInformation(
            "Publishing {EventName} integration event for Order {OrderId}",
            nameof(OrderCreated),
            domainEvent.OrderId.Value
        );

        OrderCreated integrationEvent = new(
            domainEvent.OrderId.Value,
            [
                .. domainEvent.Items.Select(x =>
                    new OrderItemDto(x.InventoryItemId, x.Quantity))
            ]
        );

        await bus.PublishAsync(integrationEvent);

        logger.LogInformation(
            "Successfully published {EventName} for Order {OrderId}",
            nameof(OrderCreated),
            domainEvent.OrderId.Value
        );
    }
}