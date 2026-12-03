using FrituurApp.Orders.Infrastructure.WebApi;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace FrituurApp.Orders.Main.Modules.WebApi;

public static class Module
{
    public static IEndpointRouteBuilder MapOrdersModule(
        this IEndpointRouteBuilder endpoints)
    {
        return endpoints.MapOrdersRoutes();
    }
}
