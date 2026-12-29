using FrituurApp.Payments.Application.Contracts.Data;
using FrituurApp.Payments.Application.Payments;
using FrituurApp.Shared.Application.Contracts.Ports;
using Microsoft.Extensions.DependencyInjection;

namespace FrituurApp.Orders.Main.Modules.Application;

public static class AppliactionModule
{
    public static IServiceCollection AddPaymentApplicationModule(
        this IServiceCollection services)
    {
        services.AddScoped<IUseCase<CreatePaymentInput, Guid>, CreatePayment>();
        services.AddScoped<IUseCase<GetAllPaymentsInput, IReadOnlyList<PaymentData>>, GetAllPayments>();
        services.AddScoped<IUseCase<GetPaymentByIdInput, PaymentData>, GetPaymentById>();
         services.AddScoped<IUseCase<GetPaymentByOrderIdInput, PaymentData>, GetPaymentByOrderId>();

        services.RegisterPolicies();
        return services;
    }

    private static IServiceCollection RegisterPolicies(this IServiceCollection services)
    {
        return services;
    }
}
