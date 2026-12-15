using FrituurApp.Main.Modules.Application;
using FrituurApp.Main.Modules.Messaging;
using FrituurApp.Main.Modules.Messaging.DomainEvents;
using FrituurApp.Main.Modules.Messaging.IntegrationEvents;
using FrituurApp.Main.Modules.Persistence.EntityFramework;
using FrituurApp.Main.Modules.WebApi;

namespace FrituurApp.Main.Modules;

public static class ModuleExtensions
{
    public static IServiceCollection AddModules(
        this IServiceCollection services, 
        IConfiguration configuration
    )
    {
        // One Wolverine message bus for the whole host; the Tickets module adds its own handlers.
        services.AddWolverine(options => options.ServiceName = "FrituurApp");

        return services
                .AddApplicationModule(configuration)
                .AddEFCoreModule(configuration)
                .AddWebApiModule(configuration)
                .AddDomainEventModule(configuration);
    }

    public static async Task<WebApplication> UseModules(this WebApplication app)
    {
        await app.UseEFCoreModule();
        if (app.Environment.IsDevelopment())
        {
            // await app.Services.MigratePaymentsDatabaseAsync();
            // await app.Services.MigrateTicketsDatabaseAsync();
        }
        
        app.UseWebApiModule();
        
        
        return app;
    }

    public static WebApplicationBuilder AddModules(
        this WebApplicationBuilder builder,
        IConfiguration configuration)
    {
        builder.Services.AddModules(configuration);
        builder.Host.AddWolverineModule();

        return builder;
    }
}