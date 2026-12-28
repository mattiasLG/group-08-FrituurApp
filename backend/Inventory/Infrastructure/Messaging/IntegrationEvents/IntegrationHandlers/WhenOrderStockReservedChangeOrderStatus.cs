using FrituurApp.Communication.Wolverine.Events.Inventory;
using FrituurApp.Inventory.Domain.Items.Events;
using Microsoft.Extensions.Logging;
using Wolverine;

namespace FrituurApp.Inventory.Infrastructure.Messaging.IntegrationEvents.IntegrationHandlers;

public sealed class WhenOrderStockReservedChangeOrderStatus(
    IMessageBus bus,
    ILogger<WhenOrderStockReservedChangeOrderStatus> logger)
    : IntegrationEventHandler<ReserveOrderResultEvent, OrderReservationResult>(
        bus,
        logger)
{
    protected override OrderReservationResult Map(ReserveOrderResultEvent domainEvent)
    {
        return new OrderReservationResult(
            domainEvent.OrderId.Value,
            domainEvent.IsSucceded
        );
    }
}