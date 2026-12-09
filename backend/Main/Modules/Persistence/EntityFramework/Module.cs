using FrituurApp.Inventory.Main.Modules.Persistence.EntityFramework;
using FrituurApp.Orders.Main.Modules.Persistence.EntityFramework;
using FrituurApp.Payments.Main.Modules.Persistence.EntityFramework;
using FrituurApp.Tickets.Main.Modules.Persistence.EntityFramework;

namespace FrituurApp.Main.Modules.Persistence.EntityFramework;

public static class PersistenceModule
{
    public static IServiceCollection AddEFCoreModule(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        return services
            .AddInventoryEFCoreModule(configuration)
            .AddOrdersEFCoreModule(configuration)
            .AddPaymentsEFCoreModule(configuration)
            .AddTicketsEFCoreModule(configuration);
    }

    /// <summary>
    /// Applies the migrations of every bounded context (and seeds Inventory).
    /// Only in Development: other environments migrate through the deployment pipeline.
    /// </summary>
    public static async Task<WebApplication> UseEFCoreModule(this WebApplication app)
    {
        if (!app.Environment.IsDevelopment())
            return app;

        await app.UseInventoryEFCoreModule();
        await app.UseOrdersEFCoreModule();
        await app.UsePaymentsEFCoreModule();
        await app.UseTicketsEFCoreModule();

        return app;
    }
}
