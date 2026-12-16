using FrituurApp.Accounts.Main.Modules.Application;
using FrituurApp.Accounts.Main.Modules.Persistence.EntityFramework;
using FrituurApp.Accounts.Main.Modules.Security;
using FrituurApp.Accounts.Main.Modules.WebApi;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FrituurApp.Accounts.Main;

/// <summary>Entry point of the Accounts context for the host.</summary>
public static class AccountsModule
{
    public static IServiceCollection AddAccountsModule(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        return services
            .AddAccountsApplicationModule()
            .AddAccountsSecurityModule(configuration)
            .AddAccountsEFCoreServices(configuration);
    }

    public static IEndpointRouteBuilder MapAccountsModule(this IEndpointRouteBuilder endpoints)
    {
        return endpoints.AddAccountsRoutes();
    }

    public static Task MigrateAccountsDatabaseAsync(this IServiceProvider services)
    {
        return AccountsEFCoreServices.MigrateAccountsDatabaseAsync(services);
    }

    public static Task SeedStaffAccountsAsync(this IServiceProvider services)
    {
        return AccountsEFCoreServices.SeedStaffAccountsAsync(services);
    }
}
