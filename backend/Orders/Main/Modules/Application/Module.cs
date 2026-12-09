using FrituurApp.Orders.Application.UseCases.GetAllOrders;
using FrituurApp.Orders.Application.UseCases.GetCatalog;
using FrituurApp.Orders.Application.UseCases.GetOrderDetails;
using FrituurApp.Orders.Application.UseCases.GetOrderStatus;
using FrituurApp.Orders.Application.UseCases.PlaceOrder;
using FrituurApp.Orders.Application.UseCases.UpdateOrderStatus;
using Microsoft.Extensions.DependencyInjection;

namespace FrituurApp.Orders.Main.Modules.Application;

public static class Module
{
    public static IServiceCollection AddOrdersApplicationModule(
        this IServiceCollection services)
    {
        services.AddScoped<GetCatalogUseCase>();
        services.AddScoped<GetOrderStatusUseCase>();
        services.AddScoped<GetOrderDetailsUseCase>();
        services.AddScoped<GetAllOrdersUseCase>();
        services.AddScoped<PlaceOrderUseCase>();
        services.AddScoped<UpdateOrderStatusUseCase>();
        return services;
    }
}
