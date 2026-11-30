using FrituurApp.Orders.Application.UseCases.GetCatalog;
using FrituurApp.Orders.Application.UseCases.GetOrderStatus;
using FrituurApp.Orders.Application.UseCases.PlaceOrder;
using Microsoft.Extensions.DependencyInjection;

namespace FrituurApp.Orders.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddOrdersApplication(
        this IServiceCollection services)
    {
        services.AddScoped<GetCatalogUseCase>();
        services.AddScoped<GetOrderStatusUseCase>();
        services.AddScoped<PlaceOrderUseCase>();

        return services;
    }
}