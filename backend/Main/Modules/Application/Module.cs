using FrituurApp.Inventory.Main.Modules.Application;
using FrituurApp.Orders.Application;
using FrituurApp.Orders.Application.Ports;
using FrituurApp.Main.Modules.Orders;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FrituurApp.Main.Modules.Application;

public static class ApplicationModule
{
    public static IServiceCollection AddApplicationModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddInventoryApplicationModule(configuration);

        services.AddOrdersApplication();

        services.AddScoped<ICatalogReader, InventoryCatalogReader>();

        return services;
    }
}
