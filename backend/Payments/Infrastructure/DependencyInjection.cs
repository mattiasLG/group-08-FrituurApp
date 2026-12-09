using FrituurApp.Payments.Application.Ports;
using FrituurApp.Payments.Domain.Repositories;
using FrituurApp.Payments.Infrastructure.Messaging;
using FrituurApp.Payments.Infrastructure.Persistence;
using FrituurApp.Payments.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FrituurApp.Payments.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddPaymentsInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString =
            configuration["Database:ConnectionString"]
            ?? throw new InvalidOperationException("Database:ConnectionString is missing.");

        var username =
            configuration["Database:Username"]
            ?? throw new InvalidOperationException(
                "Database:Username is missing. Configure it with user secrets.");

        var password =
            configuration["Database:Password"]
            ?? throw new InvalidOperationException(
                "Database:Password is missing. Configure it with user secrets.");

        connectionString = connectionString
            .Replace("{username}", username)
            .Replace("{password}", password);

        services.AddDbContext<PaymentsDbContext>(options =>
            options.UseNpgsql(
                connectionString,
                npgsql => npgsql.MigrationsHistoryTable(
                    "__EFMigrationsHistory",
                    PaymentsDbContext.Schema)));

        services.AddScoped<IPaymentRepository, EfCorePaymentRepository>();
        services.AddScoped<IPaymentProcessor, DummyPaymentProcessor>();
        services.AddScoped<IPaymentConfirmationEmailSender, ConsolePaymentConfirmationEmailSender>();
        services.AddSingleton<PaymentSucceededMessageQueue>();
        services.AddScoped<IKitchenOrderSender, QueuedKitchenOrderSender>();
        services.AddHostedService<PaymentSucceededMessageWorker>();

        services.AddOptions<PaymentProcessorOptions>()
            .BindConfiguration("Payments")
            .Validate(
                options => options.SuccessRatePercent is >= 0 and <= 100,
                "Payments:SuccessRatePercent must be between 0 and 100.")
            .ValidateOnStart();

        return services;
    }
}
