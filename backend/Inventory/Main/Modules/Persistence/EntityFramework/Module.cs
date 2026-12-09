using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace FrituurApp.Inventory.Main.Modules.Persistence.EntityFramework;

public static class PersistenceModule
{
    public static IServiceCollection AddInventoryEFCoreModule(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        return services.AddInventoryEFCoreServices(configuration);
    }

    public static async Task<WebApplication> UseInventoryEFCoreModule(this WebApplication app)
    {
        await app.ApplyInventoryMigrations();

        if (!app.Environment.IsProduction())
            await app.SeedInventoryData();

        return app;
    }
}
