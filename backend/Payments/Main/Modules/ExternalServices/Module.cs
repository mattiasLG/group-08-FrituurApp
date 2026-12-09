using FrituurApp.Payments.Application.Contracts.Ports;
using FrituurApp.Payments.Infrastructure.ExternalServices;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FrituurApp.Payments.Main.Modules.ExternalServices;

public static class ExternalServicesModule
{
    public static IServiceCollection AddPaymentsExternalServicesModule(
        this IServiceCollection services,
        IConfiguration _configuration
    )
    {
        services.AddScoped<IPaymentProcessor, DummyPaymentProcessor>();
        services.AddScoped<IPaymentConfirmationEmailSender, ConsolePaymentConfirmationEmailSender>();

        services.AddOptions<PaymentProcessorOptions>()
            .BindConfiguration(PaymentProcessorOptions.SectionName)
            .Validate(
                options => options.SuccessRatePercent is >= 0 and <= 100,
                "Payments:SuccessRatePercent must be between 0 and 100.")
            .ValidateOnStart();

        return services;
    }
}
