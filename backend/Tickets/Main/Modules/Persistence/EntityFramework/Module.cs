using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FrituurApp.Tickets.Main.Modules.Persistence.EntityFramework;

public static class PersistenceModule
{
    public static IServiceCollection AddTicketsEFCoreModule(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        return services.AddTicketsEFCoreServices(configuration);
    }

    public static async Task<WebApplication> UseTicketsEFCoreModule(this WebApplication app)
    {
        await app.ApplyTicketsMigrations();
        return app;
    }
}
