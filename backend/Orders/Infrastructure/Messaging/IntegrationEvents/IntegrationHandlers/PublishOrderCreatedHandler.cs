using FrituurApp.Communication.Wolverine.Events.Orders;
using FrituurApp.Orders.Domain.Orders.Events;
using Microsoft.Extensions.Logging;
using Wolverine;

namespace FrituurApp.Orders.Infrastructure.Messaging.IntegrationEvents.IntegrationHandlers;

public sealed class PublishOrderCreatedHandler(
    IMessageBus bus,
    ILogger<PublishOrderCreatedHandler> logger)
    : IntegrationEventHandler<OrderCreatedEvent, OrderCreated>(
        bus,
        logger)
{
    protected override OrderCreated Map(OrderCreatedEvent domainEvent)
    {
        return new OrderCreated(
            domainEvent.OrderId.Value,
            [
                .. domainEvent.Items.Select(x =>
                    new OrderItemDto(
                        x.InventoryItemId,
                        x.Quantity))
            ]
        );
    }
}