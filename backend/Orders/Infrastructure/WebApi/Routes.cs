using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace FrituurApp.Orders.Infrastructure.WebApi;

public static class Routes
{
    public static IEndpointRouteBuilder MapOrdersRoutes(
        this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapControllers();
        return endpoints;
    }
}
