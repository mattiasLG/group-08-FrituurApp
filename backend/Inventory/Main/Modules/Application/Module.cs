using FrituurApp.Inventory.Application.Contracts.Data;
using FrituurApp.Inventory.Application.Items;
using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Shared.Infrastructure.Messaging.DomainEvents;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FrituurApp.Inventory.Main.Modules.Application;

public static class ApplicationModule
{
    public static IServiceCollection AddInventoryApplicationModule(
        this IServiceCollection services,
        IConfiguration _configuration
    )
    {
        // Command use cases
        services.AddScoped<IUseCase<AddItemInput, Guid>, AddItem>();
        services.AddScoped<IUseCase<UpdateItemInput, Guid>, UpdateItem>();
        services.AddScoped<IUseCase<DeleteItemInput>, DeleteItem>();
        services.AddScoped<IUseCase<IncreaseItemStockInput>, IncreaseItemStock>();
        services.AddScoped<IUseCase<DecreaseItemStockInput>, DecreaseItemStock>();

        // Query use cases
        services.AddScoped<IUseCase<GetAllItemsInput, IReadOnlyList<ItemData>>, GetAllItems>();

        // Policies
        services.AddPolicies(typeof(AddItem).Assembly);

        return services;
    }
}
