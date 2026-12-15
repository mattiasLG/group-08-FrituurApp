using FrituurApp.Inventory.Infrastructure.Messaging.IntegrationEvents.Items.Listeners;
using Wolverine;

namespace FrituurApp.Inventory.Infrastructure.Messaging.IntegrationEvents;

public static class InventoryConfiguration
{
    public static void Configure(WolverineOptions options)
    {
        options.Discovery
            .DisableConventionalDiscovery()
            .IncludeType<WhenOrderCreatedReserveStockConsumer>();
    }
}