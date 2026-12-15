using FrituurApp.Accounts.Application.Contracts.Ports;
using FrituurApp.Accounts.Domain.Accounts;
using FrituurApp.Accounts.Infrastructure.Persistence.EntityFramework;
using FrituurApp.Accounts.Infrastructure.Persistence.EntityFramework.Configuration;
using FrituurApp.Accounts.Infrastructure.Persistence.EntityFramework.Configuration.Vendors;
using FrituurApp.Accounts.Infrastructure.Persistence.EntityFramework.Repositories;
using FrituurApp.Accounts.Infrastructure.Persistence.EntityFramework.Seeders;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FrituurApp.Accounts.Main.Modules.Persistence.EntityFramework;

public static class AccountsEFCoreServices
{
    public static IServiceCollection AddAccountsEFCoreServices(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        return services
            .AddDbContext(configuration)
            .AddScoped<IAccountRepository, AccountRepository>()
            .AddScoped<IAccountsUnitOfWork, AccountsUnitOfWork>()
            .AddScoped<StaffAccountsSeeder>();
    }

    public static async Task MigrateAccountsDatabaseAsync(this IServiceProvider services)
    {
        await using AsyncServiceScope scope = services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<AccountsDomainDbContext>().Database.MigrateAsync();
    }

    public static async Task SeedStaffAccountsAsync(this IServiceProvider services)
    {
        await using AsyncServiceScope scope = services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<StaffAccountsSeeder>().Seed();
    }

    private static IServiceCollection AddDbContext(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        string databaseProvider = configuration.GetValue<string>("Database:Provider") ?? "PostgreSQL";
        switch (databaseProvider)
        {
            case "PostgreSQL":
                services.AddDbContext<AccountsDomainDbContext, PostgresAccountsDomainDbContext>();
                break;
            default:
                throw new NotSupportedException($"Database provider '{databaseProvider}' is not supported.");
        }

        return services;
    }
}
