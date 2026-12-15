using FrituurApp.Accounts.Main;
using FrituurApp.Main.Modules.Application;
using FrituurApp.Main.Modules.Messaging.DomainEvents;
using FrituurApp.Main.Modules.Persistence.EntityFramework;
using FrituurApp.Main.Modules.WebApi;
using FrituurApp.Payments.Main;
using FrituurApp.Tickets.Main;

namespace FrituurApp.Main.Modules;

public static class ModuleExtensions
{
    public static IServiceCollection AddModules(
        this IServiceCollection services, 
        IConfiguration configuration
    )
    {
        return services
                .AddApplicationModule(configuration)
                .AddDomainEventModule(configuration)
                .AddEFCoreModule(configuration)
                .AddWebApiModule(configuration)
                .AddPaymentsModule(configuration)
                .AddTicketsModule(configuration)
                .AddAccountsModule(configuration);
    }

    public static async Task<WebApplication> UseModules(this WebApplication app)
    {
        await app.UseEFCoreModule();
        if (app.Environment.IsDevelopment())
        {
            await app.Services.MigratePaymentsDatabaseAsync();
            await app.Services.MigrateTicketsDatabaseAsync();
            await app.Services.MigrateAccountsDatabaseAsync();
            await app.Services.SeedStaffAccountsAsync();
        }
        
        app.UseWebApiModule();
        
        return app;
    }
}