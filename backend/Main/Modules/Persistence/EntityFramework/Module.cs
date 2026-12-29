using FrituurApp.Inventory.Main.Modules.Persistence.EntityFramework;
using FrituurApp.Orders.Infrastructure;
using FrituurApp.Orders.Main.Modules.Persistence.EntityFramework;
using FrituurApp.Payments.Main.Modules.Persistence.EntityFramework;

namespace FrituurApp.Main.Modules.Persistence.EntityFramework;

public static class PersistenceModule
{
    public static IServiceCollection AddEFCoreModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddInventoryEFCoreServices(configuration.GetSection("Inventory"));
        services.AddOrdersEFCoreServices(configuration.GetSection("Orders"));
        services.AddPaymentsEFCoreServices(configuration.GetSection("Payments"));

        return services;
    }

    public static Task<WebApplication> UseEFCoreModule(
        this WebApplication app)
    {
        return Task.FromResult(app);
    }
}
