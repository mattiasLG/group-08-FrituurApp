using FrituurApp.Payments.Application.Policies;
using FrituurApp.Payments.Application.UseCases.MakePayment;
using FrituurApp.Payments.Application.UseCases.PayForOrder;
using FrituurApp.Payments.Application.UseCases.GetPayment;
using Microsoft.Extensions.DependencyInjection;

namespace FrituurApp.Payments.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddPaymentsApplication(this IServiceCollection services)
    {
        services.AddScoped<MakePaymentUseCase>();
        services.AddScoped<PayForOrderUseCase>();
        services.AddScoped<GetPaymentUseCase>();
        services.AddScoped<PaymentSucceededPolicy>();

        return services;
    }
}
