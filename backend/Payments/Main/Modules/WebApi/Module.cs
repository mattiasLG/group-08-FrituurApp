using FrituurApp.Payments.Infrastructure.WebApi;
using Microsoft.AspNetCore.Routing;

namespace FrituurApp.Payments.Main.Modules.WebApi;

public static class WebApiModule
{
    public static IEndpointRouteBuilder AddPaymentRoutes(
        this IEndpointRouteBuilder endpoints)
    {
        return endpoints.MapRoutes();
    }
}
