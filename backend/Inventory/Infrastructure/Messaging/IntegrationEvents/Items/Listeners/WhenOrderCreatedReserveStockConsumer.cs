using FrituurApp.Communication.Wolverine.Events.Orders;
using FrituurApp.Inventory.Application.Items;
using FrituurApp.Shared.Application.Contracts.Ports;
using Microsoft.Extensions.Logging;

namespace FrituurApp.Inventory.Infrastructure.Messaging.IntegrationEvents.Items.Listeners;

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
            message.OrderId,
            message.Items
                .Select(item => new ItemInput(
                    item.ItemId,
                    item.Amount))
                .ToList()
                .AsReadOnly()
        );

        await reserveStock.Execute(input);
    }
}