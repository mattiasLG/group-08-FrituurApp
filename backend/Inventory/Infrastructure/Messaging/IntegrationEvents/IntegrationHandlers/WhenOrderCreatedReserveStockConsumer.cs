using FrituurApp.Communication.Wolverine.Events.Orders;
using FrituurApp.Inventory.Application.Items;
using FrituurApp.Inventory.Domain.Items;
using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Shared.Domain;
using Microsoft.Extensions.Logging;

namespace FrituurApp.Inventory.Infrastructure.Messaging.IntegrationEvents.IntegrationHandlers;

public sealed class WhenOrderCreatedReserveStockConsumer(
    IUseCase<ReserveStockInput> reserveStock,
    ILogger<WhenOrderCreatedReserveStockConsumer> logger
)
{
    public async Task HandleAsync(OrderCreated message)
    {
        logger.LogInformation(
            "Handling {EventName} for Order {OrderId}",
            nameof(OrderCreated),
            message.OrderId);

        ReserveStockInput input = new(
            EntityId.New<OrderId>(message.OrderId),
            message.Items
                .Select(item => new ItemInput(
                    EntityId.New<ItemId>(item.ItemId),
                    item.Amount))
                .ToList()
                .AsReadOnly()
        );

        await reserveStock.Execute(input);
    }
}