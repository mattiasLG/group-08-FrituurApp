using FrituurApp.Tickets.Main.Modules.Messaging.IntegrationEvents;
using Wolverine;

namespace FrituurApp.Main.Modules.Messaging.IntegrationEvents;

/// <summary>One Wolverine message bus for the whole host; each bounded context adds its own handlers and routes.</summary>
public static class IntegrationEventModule
{
    public static IServiceCollection AddIntegrationEventModule(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        services.AddWolverine(options => options.ServiceName = "FrituurApp");

        return services.AddTicketsIntegrationEventModule(configuration);
    }
}
