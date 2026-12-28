using FrituurApp.Inventory.Infrastructure.Messaging.IntegrationEvents.IntegrationHandlers;
using Wolverine;

namespace FrituurApp.Inventory.Infrastructure.Messaging.IntegrationEvents;

public static class InventoryConfiguration
{
    public static void Configure(WolverineOptions options)
    {
        options.Discovery
            .IncludeType<WhenOrderCreatedReserveStockConsumer>()
            .IncludeType<WhenOrderStockReservedChangeOrderStatus>();
    }
}