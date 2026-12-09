using FrituurApp.Orders.Infrastructure.WebApi;
using Microsoft.AspNetCore.Routing;

namespace FrituurApp.Orders.Main.Modules.WebApi;

public static class WebApiModule
{
    public static IEndpointRouteBuilder MapOrdersWebApiModule(this IEndpointRouteBuilder app)
    {
        return app.MapOrdersRoutes();
    }
}
