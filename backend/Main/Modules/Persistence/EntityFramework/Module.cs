using FrituurApp.Inventory.Main.Modules.Persistence.EntityFramework;
using FrituurApp.Orders.Infrastructure;

namespace FrituurApp.Main.Modules.Persistence.EntityFramework;

public static class PersistenceModule
{
    public static IServiceCollection AddEFCoreModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddInventoryEFCoreServices(configuration.GetSection("Inventory"));
        services.AddOrdersInfrastructure(configuration.GetSection("Orders"));

        return services;
    }

    public static Task<WebApplication> UseEFCoreModule(
        this WebApplication app)
    {
        return Task.FromResult(app);
    }
}
