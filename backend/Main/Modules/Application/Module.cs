using FrituurApp.Inventory.Main.Modules.Application;
using FrituurApp.Main.Modules.Orders;
using FrituurApp.Orders.Application.Contracts.Ports;
using FrituurApp.Orders.Main.Modules.Application;
using FrituurApp.Payments.Main.Modules.Application;
using FrituurApp.Tickets.Main.Modules.Application;

namespace FrituurApp.Main.Modules.Application;

public static class ApplicationModule
{
    public static IServiceCollection AddApplicationModule(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        services
            .AddInventoryApplicationModule(configuration)
            .AddOrdersApplicationModule(configuration)
            .AddPaymentsApplicationModule(configuration)
            .AddTicketsApplicationModule(configuration);

        // Orders reads the catalog of Inventory through this anti-corruption layer.
        services.AddScoped<ICatalogReader, InventoryCatalogReader>();

        return services;
    }
}
