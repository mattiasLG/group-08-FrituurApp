using FrituurApp.Orders.Application.Contracts.Ports;
using FrituurApp.Orders.Domain.Orders;
using FrituurApp.Orders.Infrastructure.Persistence.EntityFramework;
using FrituurApp.Orders.Infrastructure.Persistence.EntityFramework.Configuration;
using FrituurApp.Orders.Infrastructure.Persistence.EntityFramework.Queries;
using FrituurApp.Orders.Infrastructure.Persistence.EntityFramework.Repositories;
using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Configuration;
using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Interceptors;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FrituurApp.Orders.Main.Modules.Persistence.EntityFramework;

public static class EFCoreServices
{
    public static IServiceCollection AddOrdersEFCoreServices(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        return services
            .AddDbContexts(configuration)
            .AddRepositories()
            .AddQueries()
            .AddUnitOfWork();
    }

    public static async Task<WebApplication> ApplyOrdersMigrations(this WebApplication app)
    {
        await using AsyncServiceScope scope = app.Services.CreateAsyncScope();
        OrdersDbContext context = scope.ServiceProvider.GetRequiredService<OrdersDbContext>();

        await context.Database.MigrateAsync();

        return app;
    }

    private static IServiceCollection AddDbContexts(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        string? databaseProvider = configuration.GetValue<string>("Database:Provider");
        if (databaseProvider != "PostgreSQL")
            throw new NotSupportedException($"Database provider '{databaseProvider}' is not supported.");

        services.AddDbContext<OrdersDbContext>((serviceProvider, options) => options
            .UseNpgsql(configuration.BuildConnectionString())
            .AddInterceptors(serviceProvider.GetRequiredService<PublishDomainEventsInterceptor>()));

        services.AddDbContext<OrdersQueryDbContext>(options => options
            .UseNpgsql(configuration.BuildConnectionString()));

        return services;
    }

    private static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        return services.AddScoped<IOrderRepository, OrderRepository>();
    }

    private static IServiceCollection AddQueries(this IServiceCollection services)
    {
        return services
            .AddScoped<IAllOrdersQuery, AllOrdersQuery>()
            .AddScoped<IOrderByIdQuery, OrderByIdQuery>()
            .AddScoped<IOrderStatusByIdQuery, OrderStatusByIdQuery>();
    }

    private static IServiceCollection AddUnitOfWork(this IServiceCollection services)
    {
        return services.AddScoped<IOrdersUnitOfWork, OrdersUnitOfWork>();
    }
}
