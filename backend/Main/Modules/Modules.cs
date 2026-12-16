using FrituurApp.Communication.Wolverine;
using FrituurApp.Communication.Wolverine.ExtensionMethodes;
using FrituurApp.Main.Modules.Application;
using FrituurApp.Main.Modules.Messaging.DomainEvents;
using FrituurApp.Main.Modules.Messaging.IntegrationEvents;
using FrituurApp.Main.Modules.Persistence.EntityFramework;
using FrituurApp.Main.Modules.WebApi;

namespace FrituurApp.Main.Modules;

public static class ModuleExtensions
{
    public static IServiceCollection AddModules(
        this IServiceCollection services,
        IConfiguration configuration,
        IHostEnvironment environment
    )
    {
        services
                .AddApplicationModule(configuration)
                .AddEFCoreModule(configuration)
                .AddWebApiModule(configuration)
                .AddDomainEventModule(configuration);
        
        if (environment.IsDevelopment())
        {
            services.AddWolverineDashboardModule(configuration);
        }

        return services;
    }

    public static async Task<WebApplication> UseModules(this WebApplication app)
    {
        await app.UseEFCoreModule();
        if (app.Environment.IsDevelopment())
        {
            app.Services.ListWolverineHandlers();

            app.UseWolverineDashboardModule();
        }

        app.UseWebApiModule();


        return app;
    }

    public static WebApplicationBuilder AddModules(
        this WebApplicationBuilder builder,
        IConfiguration configuration)
    {
        builder.Services.AddModules(configuration, builder.Environment);
        builder.Host.AddWolverineModule(configuration);

        return builder;
    }
}