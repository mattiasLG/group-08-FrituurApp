using Aornis;
using FrituurApp.Orders.Application.Catalog;
using FrituurApp.Orders.Application.Contracts.Data;
using FrituurApp.Orders.Application.Orders;
using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Shared.Infrastructure.Messaging.DomainEvents;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FrituurApp.Orders.Main.Modules.Application;

public static class ApplicationModule
{
    public static IServiceCollection AddOrdersApplicationModule(
        this IServiceCollection services,
        IConfiguration _configuration
    )
    {
        // Command use cases
        services.AddScoped<IUseCase<PlaceOrderInput, PlaceOrderOutput>, PlaceOrder>();
        services.AddScoped<IUseCase<UpdateOrderStatusInput, OrderStatusData>, UpdateOrderStatus>();

        // Query use cases
        services.AddScoped<IUseCase<GetAllOrdersInput, IReadOnlyList<OrderData>>, GetAllOrders>();
        services.AddScoped<IUseCase<GetOrderDetailsInput, Optional<OrderData>>, GetOrderDetails>();
        services.AddScoped<IUseCase<GetOrderStatusInput, Optional<OrderStatusData>>, GetOrderStatus>();
        services.AddScoped<IUseCase<GetCatalogInput, IReadOnlyList<CatalogItemData>>, GetCatalog>();

        // Policies
        services.AddPolicies(typeof(PlaceOrder).Assembly);

        return services;
    }
}
