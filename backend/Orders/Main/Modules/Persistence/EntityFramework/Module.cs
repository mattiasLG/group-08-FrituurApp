using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FrituurApp.Orders.Main.Modules.Persistence.EntityFramework;

public static class PersistenceModule
{
    public static IServiceCollection AddOrdersEFCoreModule(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        return services.AddOrdersEFCoreServices(configuration);
    }

    public static async Task<WebApplication> UseOrdersEFCoreModule(this WebApplication app)
    {
        await app.ApplyOrdersMigrations();
        return app;
    }
}
