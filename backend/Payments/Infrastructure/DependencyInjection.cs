using FrituurApp.Payments.Application.Ports;
using FrituurApp.Payments.Domain.Repositories;
using FrituurApp.Payments.Infrastructure.Messaging;
using FrituurApp.Payments.Infrastructure.Persistence;
using FrituurApp.Payments.Infrastructure.Persistence.Configuration;
using FrituurApp.Payments.Infrastructure.Persistence.Configuration.Vendors;
using FrituurApp.Payments.Infrastructure.Persistence.Queries;
using FrituurApp.Payments.Infrastructure.Persistence.Repositories;
using FrituurApp.Payments.Infrastructure.Services;
using FrituurApp.Payments.Application.Contracts.Ports;
using Microsoft.Extensions.Logging;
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
        string databaseProvider = configuration.GetValue<string>("Payments:Database:Provider")
            ?? throw new InvalidOperationException("Payments:Database:Provider is missing.");

        switch (databaseProvider)
        {
            case "PostgreSQL":
                services.AddDbContext<PaymentsDomainDbContext, PostgresDomainDbContext>();
                services.AddDbContext<PaymentsQueryDbContext, PostgresQueryDbContext>();
                break;
            default:
                throw new NotSupportedException(
                    $"Database provider '{databaseProvider}' is not supported for Payments.");
        }

        services.AddScoped<IPaymentRepository, PaymentRepository>();
        services.AddScoped<IGetPayment, GetPaymentDataQuery>();
        services.AddScoped<IPaymentUnitOfWork>(serviceProvider =>
        {
            var unitOfWork = new PaymentsUnitOfWork(
                serviceProvider.GetRequiredService<PaymentsDomainDbContext>(),
                serviceProvider.GetRequiredService<ILogger<PaymentsUnitOfWork>>());
            unitOfWork.RegisterRepository(
                serviceProvider.GetRequiredService<IPaymentRepository>());
            return unitOfWork;
        });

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
