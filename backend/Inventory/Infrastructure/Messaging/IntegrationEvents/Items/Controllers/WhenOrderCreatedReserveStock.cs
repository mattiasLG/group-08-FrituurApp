using FrituurApp.Inventory.Application.Items;
using FrituurApp.Inventory.Infrastructure.Messaging.IntegrationEvents.Messages;
using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Shared.Infrastructure.Messaging.IntegrationEvents.Contracts;
using FrituurApp.Shared.Logging;
using Microsoft.Extensions.Logging;

namespace FrituurApp.Inventory.Infrastructure.Messaging.IntegrationEvents.Items.Controllers;

public sealed class WhenOrderCreatedReserveStock(
    IUseCase<ReserveStockInput> reserveStock,
    ILogger<WhenOrderCreatedReserveStock> logger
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