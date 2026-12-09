using FrituurApp.Orders.Application;
using Microsoft.Extensions.DependencyInjection;

namespace FrituurApp.Orders.Main.Modules.Application;

public static class Module
{
    public static IServiceCollection AddOrdersApplicationModule(
        this IServiceCollection services)
    {
        return services.AddOrdersApplication();
    }
}
