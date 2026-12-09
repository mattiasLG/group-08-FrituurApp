using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Interceptors;

using FrituurApp.Orders.Domain.Repositories;
using FrituurApp.Orders.Application.Ports;
using FrituurApp.Orders.Infrastructure.Persistence.EntityFramework;
using FrituurApp.Orders.Infrastructure.Persistence.EntityFramework.Configuration;
using FrituurApp.Orders.Infrastructure.Persistence.EntityFramework.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FrituurApp.Orders.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddOrdersInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        string databaseProvider =
            configuration.GetValue<string>("Database:Provider")!;

        switch (databaseProvider)
        {
            case "PostgreSQL":
                services.AddDbContext<OrdersDbContext>((sp, options) =>
                {
                    string connectionString =
                        configuration.GetValue<string>("Database:ConnectionString")!;

                    string username =
                        configuration.GetValue<string>("Database:Username")!;

                    string password =
                        configuration.GetValue<string>("Database:Password")!;

                    connectionString = connectionString
                        .Replace("{username}", username)
                        .Replace("{password}", password);

                    options.UseNpgsql(connectionString)
                        .AddInterceptors(sp.GetRequiredService<PublishDomainEventsInterceptor>());
                });
                break;

            default:
                throw new NotSupportedException(
                    $"Database provider '{databaseProvider}' is not supported.");
        }

        services.AddScoped<OrderQueries>();
        services.AddScoped<IOrdersQuery>(sp => sp.GetRequiredService<OrderQueries>());
        services.AddScoped<IOrderDetailsQuery>(sp => sp.GetRequiredService<OrderQueries>());
        services.AddScoped<IOrderStatusQuery>(sp => sp.GetRequiredService<OrderQueries>());
        services.AddScoped<IOrderRepository, EfCoreOrderRepository>();
        services.AddScoped<IOrdersUnitOfWork, OrdersUnitOfWork>();

        return services;
    }
}
