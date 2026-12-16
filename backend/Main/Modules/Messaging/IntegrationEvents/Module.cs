using FrituurApp.Communication.Wolverine;
using FrituurApp.Inventory.Main.Modules.Messaging.IntegrationEvents;
using FrituurApp.Orders.Main.Modules.Messaging.IntegrationEvents;
using Wolverine;

namespace FrituurApp.Main.Modules.Messaging.IntegrationEvents;

public static class MessagingModule
{
    public static IHostBuilder AddWolverineModule(
        this IHostBuilder hostBuilder)
    {
        return hostBuilder.UseWolverine(options =>
        {
            options.AddCommunicationModule()
                   .AddInventoryModule()
                   .AddOrdersModule();
        });
    }
}