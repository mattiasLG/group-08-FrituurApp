using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Builder;
using FrituurApp.Inventory.Infrastructure.Persistence.EntityFramework;
using FrituurApp.Inventory.Infrastructure.Persistence.EntityFramework.Configuration;
using Microsoft.Extensions.Logging;
using FrituurApp.Inventory.Infrastructure.Persistence.EntityFramework.Seeders;
using Microsoft.EntityFrameworkCore;
using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Configuration;
using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Interceptors;
using FrituurApp.Inventory.Infrastructure.Persistence.EntityFramework.Configuration.Vendors;
using FrituurApp.Inventory.Domain.Items;
using FrituurApp.Inventory.Infrastructure.Persistence.EntityFramework.Repositories;
using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Inventory.Application.Items;
using FrituurApp.Inventory.Application.Contracts.Data;
using FrituurApp.Inventory.Application.Contracts.Ports;


namespace FrituurApp.Inventory.Main.Modules.Persistence.EntityFramework;

public static class EFCoreServices
{
    public static IServiceCollection AddInventoryEFCoreServices(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        return services
            .AddInterceptors()
            .AddSeeders()
            .AddDbContext(configuration)
            .AddRepositories()
            .AddQueries()
            .AddUnitOfWork();
    }

        private static IServiceCollection AddUnitOfWork(
        this IServiceCollection services
    )
    {
        return services
            .AddScoped<IInventoryUnitOfWork, EntityFrameworkUoW>(sp =>
            {
                ILogger<EntityFrameworkUoW> logger =
                    sp.GetRequiredService<ILogger<EntityFrameworkUoW>>();

                InventoryDomainDbContext context =
                    sp.GetRequiredService<InventoryDomainDbContext>();

                EntityFrameworkUoW uow = new (
                    context,
                    logger
                );

                uow.RegisterRepository(
                    sp.GetRequiredService<IItemRepository>()
                );

                return uow;
            });
    }

    private static IServiceCollection AddSeeders(
        this IServiceCollection services
    )
    {
        return services.AddScoped<DomainDbSeeder>();
    }

    private static IServiceCollection AddRepositories(
        this IServiceCollection services
    )
    {
        return services.AddScoped<IItemRepository, ItemRepository>();
    }

    private static IServiceCollection AddQueries(
        this IServiceCollection services
    )
    {
        return services.AddScoped<IUseCase<GetAllItemsInput, IReadOnlyList<ItemData>>, GetAllItems>();;
    }
    
    public static WebApplication ApplyMigrations(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DomainDbContext>();

        context.Database.Migrate();

        return app;
    }

    public static async Task<WebApplication> SeedData(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        DomainDbSeeder seeder = scope.ServiceProvider.GetRequiredService<DomainDbSeeder>();
        
        await seeder.Seed();

        return app;
    }
    private static IServiceCollection AddInterceptors(
        this IServiceCollection services
    )
    {
        return services
            .AddScoped<PublishDomainEventsInterceptor>();
    }

    private static IServiceCollection AddDbContext(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        string databaseProvider = configuration.GetValue<string>("Database:Provider")!;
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