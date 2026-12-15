using System.Reflection;
using FrituurApp.Orders.Infrastructure.Messaging.IntegrationEvents.Publishers;
using Wolverine;

namespace FrituurApp.Orders.Infrastructure.Messaging.IntegrationEvents;
public static class OrdersConfiguration
{
    public static void Configure(WolverineOptions options)
    {
        options.Discovery
            .DisableConventionalDiscovery()
            .IncludeType<PublishOrderCreatedHandler>();
    }
}