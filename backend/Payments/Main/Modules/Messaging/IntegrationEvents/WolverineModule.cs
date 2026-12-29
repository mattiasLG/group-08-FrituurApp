using FrituurApp.Payments.Infrastructure.Messaging.IntegrationEvents;
using Wolverine;

namespace FrituurApp.Payments.Main.Modules.Messaging.IntegrationEvents;

public static class OrdersModuleExtensions
{
    public static WolverineOptions AddPaymentsModule(
        this WolverineOptions options)
    {
        PaymentsConfiguration.Configure(options);
        return options;
    }
}