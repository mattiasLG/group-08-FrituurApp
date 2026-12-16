using FrituurApp.Inventory.Infrastructure.Messaging.IntegrationEvents;
using Wolverine;

namespace FrituurApp.Inventory.Main.Modules.Messaging.IntegrationEvents;

public static class InventoryModuleExtensions
{
    public static WolverineOptions AddInventoryModule(
        this WolverineOptions options)
    {
        InventoryConfiguration.Configure(options);
        return options;
    }
}