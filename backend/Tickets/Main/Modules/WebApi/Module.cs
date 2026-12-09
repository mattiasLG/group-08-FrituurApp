using FrituurApp.Tickets.Infrastructure.WebApi;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace FrituurApp.Tickets.Main.Modules.WebApi;

public static class WebApiModule
{
    public static IEndpointRouteBuilder MapTicketsWebApiModule(this IEndpointRouteBuilder app)
    {
        IHostEnvironment environment = app.ServiceProvider.GetRequiredService<IHostEnvironment>();

        return app.MapTicketsRoutes(includeDevelopmentRoutes: environment.IsDevelopment());
    }
}
