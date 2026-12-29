using FrituurApp.Inventory.Infrastructure.Persistence.EntityFramework.Configuration.Vendors;
using FrituurApp.Orders.Infrastructure.Persistence.EntityFramework;
using FrituurApp.Payments.Application.Contracts.Ports;
using FrituurApp.Payments.Application.Ports;
using FrituurApp.Payments.Domain.Repositories;
using FrituurApp.Payments.Infrastructure.Persistence.Configuration;
using FrituurApp.Payments.Infrastructure.Persistence.Configuration.Vendors;
using FrituurApp.Payments.Infrastructure.Persistence.Queries;
using FrituurApp.Payments.Infrastructure.Persistence.Repositories;
using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Configuration;
using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Interceptors;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace FrituurApp.Payments.Main.Modules.Persistence.EntityFramework;

public static class EFCoreServices
{
    public static IServiceCollection AddPaymentsEFCoreServices(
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
            .AddScoped<IPaymentUnitOfWork, EntityFrameworkUoW>(sp =>
            {
                ILogger<EntityFrameworkUoW> logger =
                    sp.GetRequiredService<ILogger<EntityFrameworkUoW>>();

                PaymentsDomainDbContext context =
                    sp.GetRequiredService<PaymentsDomainDbContext>();

                EntityFrameworkUoW uow = new(
                    context,
                    logger
                );

                uow.RegisterRepository(
                    sp.GetRequiredService<IPaymentRepository>()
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
        return services.AddScoped<IPaymentRepository, PaymentRepository>();
    }

    private static IServiceCollection AddQueries(
        this IServiceCollection services
    )
    {
        services.AddScoped<IGetAllPayments, GetAllPatmentsQuery>();
        services.AddScoped<IGetPaymentById, GetPatmentByIdQuery>();
        services.AddScoped<IGetPaymentByOrderId, GetPaymentByOrderIdQuery>();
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
                services.AddDbContext<PaymentsDomainDbContext, PostgresDomainDbContext>();
                services.AddDbContext<PaymentsQueryDbContext, PostgresQueryDbContext>();
                break;
            default:
                throw new NotSupportedException($"Database provider '{databaseProvider}' is not supported.");
        }

        return services;
    }
}

internal interface IOrderUnitOfWork
{
}