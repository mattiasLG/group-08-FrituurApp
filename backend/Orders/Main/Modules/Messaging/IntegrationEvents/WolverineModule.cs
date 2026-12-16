using FrituurApp.Orders.Infrastructure.Messaging.IntegrationEvents;
using Wolverine;

namespace FrituurApp.Orders.Main.Modules.Messaging.IntegrationEvents;

public static class OrdersModuleExtensions
{
    public static WolverineOptions AddOrdersModule(
        this WolverineOptions options)
    {
        OrdersConfiguration.Configure(options);
        return options;
    }
}