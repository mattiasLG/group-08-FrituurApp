using FrituurApp.Orders.Infrastructure.WebApi;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace FrituurApp.Orders.Main.Modules.WebApi;

public static class WebApiModule
{
    public static IEndpointRouteBuilder AddOrderRoutes(
        this IEndpointRouteBuilder endpoints)
    {
        return endpoints.MapRoutes();
    }
}
