using FrituurApp.Shared.Infrastructure.Messaging.DomainEvents;
using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Orders.Application.DTOs;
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
        services.AddDomainEventServices();
        services.AddScoped<IUseCase<GetCatalogQuery, IReadOnlyList<CatalogItemDto>>, GetCatalogUseCase>();
        services.AddScoped<IUseCase<GetOrderStatusQuery, OrderStatusDto>, GetOrderStatusUseCase>();
        services.AddScoped<IUseCase<GetOrderDetailsQuery, OrderDetailsDto>, GetOrderDetailsUseCase>();
        services.AddScoped<IUseCase<GetAllOrdersQuery, IReadOnlyList<OrderDetailsDto>>, GetAllOrdersUseCase>();
        services.AddScoped<IUseCase<PlaceOrderCommand, OrderCreatedDto>, PlaceOrderUseCase>();
        services.AddScoped<IUseCase<UpdateOrderStatusCommand, OrderStatusDto>, UpdateOrderStatusUseCase>();
        return services;
    }
}
