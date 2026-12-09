using Aornis;
using FrituurApp.Payments.Application.Contracts.Data;
using FrituurApp.Payments.Application.Payments;
using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Shared.Infrastructure.Messaging.DomainEvents;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FrituurApp.Payments.Main.Modules.Application;

public static class ApplicationModule
{
    public static IServiceCollection AddPaymentsApplicationModule(
        this IServiceCollection services,
        IConfiguration _configuration
    )
    {
        // Command use cases
        services.AddScoped<IUseCase<MakePaymentInput, PaymentData>, MakePayment>();
        services.AddScoped<IUseCase<PayForOrderInput, PaymentData>, PayForOrder>();

        // Query use cases
        services.AddScoped<IUseCase<GetPaymentInput, Optional<PaymentData>>, GetPayment>();

        // Policies
        services.AddPolicies(typeof(PayForOrder).Assembly);

        return services;
    }
}
