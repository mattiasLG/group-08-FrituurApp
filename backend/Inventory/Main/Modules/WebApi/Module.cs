using FrituurApp.Inventory.Infrastructure.WebApi;
using Microsoft.AspNetCore.Routing;

namespace FrituurApp.Inventory.Main.Modules.WebApi;

public static class WebApiModule
{
    public static IEndpointRouteBuilder MapInventoryWebApiModule(this IEndpointRouteBuilder app)
    {
        return app.MapInventoryRoutes();
    }
}
