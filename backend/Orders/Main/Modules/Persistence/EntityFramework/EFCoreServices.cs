using FrituurApp.Orders.Application.Contracts.Data;
using FrituurApp.Orders.Application.Contracts.Ports;
using FrituurApp.Orders.Application.Orders;
using FrituurApp.Orders.Domain.Orders;
using FrituurApp.Orders.Infrastructure;
using FrituurApp.Orders.Infrastructure.Persistence.EntityFramework;
using FrituurApp.Orders.Infrastructure.Persistence.EntityFramework.Configuration;
using FrituurApp.Orders.Infrastructure.Persistence.EntityFramework.Configuration.Vendors;
using FrituurApp.Orders.Infrastructure.Persistence.EntityFramework.Queries;
using FrituurApp.Orders.Infrastructure.Persistence.EntityFramework.Repositories;
using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Configuration;
using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Interceptors;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace FrituurApp.Orders.Main.Modules.Persistence.EntityFramework;

public static class EFCoreServices
{
    public static IServiceCollection AddOrdersEFCoreServices(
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
            .AddScoped<IUnitOfWork, EntityFrameworkUoW>(sp =>
            {
                ILogger<EntityFrameworkUoW> logger =
                    sp.GetRequiredService<ILogger<EntityFrameworkUoW>>();

                OrderDomainDbContext context =
                    sp.GetRequiredService<OrderDomainDbContext>();

                EntityFrameworkUoW uow = new (
                    context,
                    logger
                );

                uow.RegisterRepository(
                    sp.GetRequiredService<IOrderRepository>()
                );

                return uow;
            });
    }

    private static IServiceCollection AddSeeders(
        this IServiceCollection services
    )
    {
        return services;
    }

    private static IServiceCollection AddRepositories(
        this IServiceCollection services
    )
    {
        return services.AddScoped<IOrderRepository, OrderRepository>();
    }

    private static IServiceCollection AddQueries(
        this IServiceCollection services
    )
    {
        services.AddScoped<IGetAllOrders, GetAllOrdersQuery>();
        services.AddScoped<IGetOrderById, GetOrderByIdQuery>();
        return services;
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
                services.AddDbContext<OrderDomainDbContext, PostgresDomainDbContext>();
                services.AddDbContext<OrderQueryDbContext, PostgresQueryDbContext>();
                break;
            default:
                throw new NotSupportedException($"Database provider '{databaseProvider}' is not supported.");
        }

        return services;
    }
}