using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FrituurApp.Payments.Main.Modules.Persistence.EntityFramework;

public static class PersistenceModule
{
    public static IServiceCollection AddPaymentsEFCoreModule(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        return services.AddPaymentsEFCoreServices(configuration);
    }

    public static async Task<WebApplication> UsePaymentsEFCoreModule(this WebApplication app)
    {
        await app.ApplyPaymentsMigrations();
        return app;
    }
}
