using FrituurApp.Inventory.Main.Modules.Application;
using FrituurApp.Orders.Application;
using FrituurApp.Orders.Main.Modules.Application;

namespace FrituurApp.Main.Modules.Application;

public static class ApplicationModule
{
    public static IServiceCollection AddApplicationModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddInventoryApplicationModule(configuration);
        services.AddOrdersApplicationModule();

        return services;
    }
}
