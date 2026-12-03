using FrituurApp.Tickets.Application;
using FrituurApp.Tickets.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FrituurApp.Tickets.Main;

public static class TicketsModule
{
    public static IServiceCollection AddTicketsModule(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        return services
            .AddTicketsApplication()
            .AddTicketsInfrastructure(configuration);
    }
}
