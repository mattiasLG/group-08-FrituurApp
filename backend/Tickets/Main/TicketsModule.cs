using FrituurApp.Tickets.Main.Modules.Application;
using FrituurApp.Tickets.Main.Modules.Messaging.DomainEvents;
using FrituurApp.Tickets.Main.Modules.Messaging.IntegrationEvents;
using FrituurApp.Tickets.Main.Modules.Persistence.EntityFramework;
using FrituurApp.Tickets.Main.Modules.WebApi;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FrituurApp.Tickets.Main;

/// <summary>Entry point of the kitchen for the host: wires the Tickets modules together.</summary>
public static class TicketsModule
{
    public static IServiceCollection AddTicketsModule(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        return services
            .AddTicketsApplicationModule()
            .AddTicketsDomainEventModule()
            .AddTicketsIntegrationEventModule()
            .AddTicketsEFCoreServices(configuration);
    }

    public static IEndpointRouteBuilder MapTicketsModule(this IEndpointRouteBuilder endpoints)
    {
        return endpoints.AddTicketsRoutes();
    }

    public static Task MigrateTicketsDatabaseAsync(this IServiceProvider services)
    {
        return TicketsEFCoreServices.MigrateTicketsDatabaseAsync(services);
    }
}
