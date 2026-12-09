using FrituurApp.Inventory.Application.Contracts.Ports;
using FrituurApp.Inventory.Domain.Items;
using FrituurApp.Inventory.Infrastructure.Persistence.EntityFramework;
using FrituurApp.Inventory.Infrastructure.Persistence.EntityFramework.Configuration;
using FrituurApp.Inventory.Infrastructure.Persistence.EntityFramework.Configuration.Vendors;
using FrituurApp.Inventory.Infrastructure.Persistence.EntityFramework.Queries;
using FrituurApp.Inventory.Infrastructure.Persistence.EntityFramework.Repositories;
using FrituurApp.Inventory.Infrastructure.Persistence.EntityFramework.Seeders;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FrituurApp.Inventory.Main.Modules.Persistence.EntityFramework;

public static class EFCoreServices
{
    public static IServiceCollection AddInventoryEFCoreServices(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        return services
            .AddSeeders()
            .AddDbContexts(configuration)
            .AddRepositories()
            .AddQueries()
            .AddUnitOfWork();
    }

    public static async Task<WebApplication> ApplyInventoryMigrations(this WebApplication app)
    {
        await using AsyncServiceScope scope = app.Services.CreateAsyncScope();
        InventoryDomainDbContext context = scope.ServiceProvider.GetRequiredService<InventoryDomainDbContext>();

        await context.Database.MigrateAsync();

        return app;
    }

    public static async Task<WebApplication> SeedInventoryData(this WebApplication app)
    {
        await using AsyncServiceScope scope = app.Services.CreateAsyncScope();
        DomainDbSeeder seeder = scope.ServiceProvider.GetRequiredService<DomainDbSeeder>();

        await seeder.Seed();

        return app;
    }

    private static IServiceCollection AddUnitOfWork(this IServiceCollection services)
    {
        return services.AddScoped<IInventoryUnitOfWork, InventoryUnitOfWork>();
    }

    private static IServiceCollection AddSeeders(this IServiceCollection services)
    {
        return services.AddScoped<DomainDbSeeder>();
    }

    private static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        return services.AddScoped<IItemRepository, ItemRepository>();
    }

    private static IServiceCollection AddQueries(this IServiceCollection services)
    {
        return services.AddScoped<IAllItemsQuery, AllItemsQuery>();
    }

    private static IServiceCollection AddDbContexts(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        string? databaseProvider = configuration.GetValue<string>("Database:Provider");
        switch (databaseProvider)
        {
            case "PostgreSQL":
                services.AddDbContext<InventoryDomainDbContext, PostgresDomainDbContext>();
                services.AddDbContext<InventoryQueryDbContext, PostgresQueryDbContext>();
                break;
            default:
                throw new NotSupportedException($"Database provider '{databaseProvider}' is not supported.");
        }

        return services;
    }
}
