using FrituurApp.Communication.Wolverine;
using FrituurApp.Inventory.Infrastructure.Messaging.IntegrationEvents;
using FrituurApp.Orders.Infrastructure.Messaging.IntegrationEvents;
using Wolverine;

namespace FrituurApp.Main.Modules.Messaging.IntegrationEvents;

public static class MessagingModule
{
    public static IHostBuilder AddWolverineModule(
        this IHostBuilder hostBuilder)
    {
        return hostBuilder.UseWolverine(options =>
        {
            CommunicationConfiguration.Configure(options);
            InventoryConfiguration.Configure(options);
            OrdersConfiguration.Configure(options);
        });
    }
}