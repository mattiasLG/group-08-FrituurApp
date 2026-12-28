using FrituurApp.Orders.Application.Contracts.Data;
using FrituurApp.Orders.Application.Orders;
using FrituurApp.Shared.Application.Contracts.Ports;
using Microsoft.Extensions.DependencyInjection;

namespace FrituurApp.Orders.Main.Modules.Application;

public static class AppliactionModule
{
    public static IServiceCollection AddOrdersApplicationModule(
        this IServiceCollection services)
    {
        services.AddScoped<IUseCase<CreateOrderInput, Guid>, CreateOrder>();
        services.AddScoped<IUseCase<DeleteOrderInput>, DeleteOrder>();
        services.AddScoped<IUseCase<UpdateOrderInput, Guid>, UpdateOrder>();
        services.AddScoped<IUseCase<UpdateOrderStatusInput>, UpdateOrderStatus>();
        services.AddScoped<IUseCase<GetAllOrdersInput, IReadOnlyList<OrderData>>, GetAllOrders>();
        services.AddScoped<IUseCase<GetOrderByIdInput, OrderData>, GetOrderById>();
        services.AddScoped<IUseCase<HandleOrderReservationResultInput>, HandleOrderReservationResult>();
        services.AddScoped<IUseCase<SetOrderToPayingStatusInput>, SetOrderToPayingStatus>();
        services.AddScoped<IUseCase<HandlePaymentPayedResultInput>, HandlePaymentPayedResult>();

        services.RegisterPolicies();
        return services;
    }

    private static IServiceCollection RegisterPolicies(this IServiceCollection services)
    {
        return services;
    }
}
