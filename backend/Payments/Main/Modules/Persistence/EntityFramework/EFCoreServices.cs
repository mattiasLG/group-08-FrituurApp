using FrituurApp.Payments.Application.Contracts.Ports;
using FrituurApp.Payments.Domain.Payments;
using FrituurApp.Payments.Infrastructure.Persistence.EntityFramework;
using FrituurApp.Payments.Infrastructure.Persistence.EntityFramework.Configuration;
using FrituurApp.Payments.Infrastructure.Persistence.EntityFramework.Queries;
using FrituurApp.Payments.Infrastructure.Persistence.EntityFramework.Repositories;
using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Configuration;
using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Interceptors;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FrituurApp.Payments.Main.Modules.Persistence.EntityFramework;

public static class EFCoreServices
{
    public static IServiceCollection AddPaymentsEFCoreServices(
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

    public static async Task<WebApplication> ApplyPaymentsMigrations(this WebApplication app)
    {
        await using AsyncServiceScope scope = app.Services.CreateAsyncScope();
        PaymentsDbContext context = scope.ServiceProvider.GetRequiredService<PaymentsDbContext>();

        await context.Database.MigrateAsync();

        return app;
    }

    private static IServiceCollection AddDbContexts(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        services.AddDbContext<PaymentsDbContext>((serviceProvider, options) => options
            .UseNpgsql(
                configuration.BuildConnectionString(),
                npgsql => npgsql.MigrationsHistoryTable("__EFMigrationsHistory", PaymentsDbContext.Schema))
            .AddInterceptors(serviceProvider.GetRequiredService<PublishDomainEventsInterceptor>()));

        services.AddDbContext<PaymentsQueryDbContext>(options => options
            .UseNpgsql(configuration.BuildConnectionString()));

        return services;
    }

    private static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        return services.AddScoped<IPaymentRepository, PaymentRepository>();
    }

    private static IServiceCollection AddQueries(this IServiceCollection services)
    {
        return services.AddScoped<IPaymentByIdQuery, PaymentByIdQuery>();
    }

    private static IServiceCollection AddUnitOfWork(this IServiceCollection services)
    {
        return services.AddScoped<IPaymentsUnitOfWork, PaymentsUnitOfWork>();
    }
}
