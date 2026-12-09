using FrituurApp.Shared.Infrastructure.Messaging.DomainEvents;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Inventory.Application.Items;
using FrituurApp.Inventory.Application.Contracts.Ports;
using FrituurApp.Inventory.Infrastructure.Persistence.EntityFramework.Queries;

namespace FrituurApp.Inventory.Main.Modules.Application;

public static class ApplicationModule
{
    public static IServiceCollection AddInventoryApplicationModule(
        this IServiceCollection services,
        IConfiguration _configuration
    )
    {
        services.AddScoped<IUseCase<AddItemInput, Guid>, AddItem>();
        services.AddScoped<IUseCase<DeleteItemInput>, DeleteItem>();
        services.AddScoped<IGetAllItems, GetAllItemsQuery>();
        services.AddScoped<IUseCase<IncreaseItemStockInput>, IncreaseItemStock>();
        services.AddScoped<IUseCase<DecreaseItemStockInput>, DecreaseItemStock>();
        services.AddScoped<IUseCase<UpdateItemInput, Guid>, UpdateItem>();
        services.RegisterPolicies();
        return services.AddDomainEventServices();
    }

    private static IServiceCollection RegisterPolicies(this IServiceCollection services)
    {
        return services;
    }
}