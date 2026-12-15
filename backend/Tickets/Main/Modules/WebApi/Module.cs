using FrituurApp.Tickets.Infrastructure.WebApi;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace FrituurApp.Tickets.Main.Modules.WebApi;

public static class TicketsWebApiModule
{
    public static IEndpointRouteBuilder AddTicketsRoutes(this IEndpointRouteBuilder endpoints)
    {
        IHostEnvironment environment = endpoints.ServiceProvider.GetRequiredService<IHostEnvironment>();

        return endpoints.MapTicketsRoutes(includeDevelopmentRoutes: environment.IsDevelopment());
    }
}
