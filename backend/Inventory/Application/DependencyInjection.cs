using FrituurApp.Inventory.Application.UseCases.AddItem;
using FrituurApp.Inventory.Application.UseCases.DeleteItem;
using FrituurApp.Inventory.Application.UseCases.GetAllItemStocks;
using FrituurApp.Inventory.Application.UseCases.GetAllItems;
using FrituurApp.Inventory.Application.UseCases.UpdateItem;
using Microsoft.Extensions.DependencyInjection;

namespace FrituurApp.Inventory.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddInventoryApplication(this IServiceCollection services)
    {
        services.AddScoped<AddItemUseCase>();
        services.AddScoped<UpdateItemUseCase>();
        services.AddScoped<DeleteItemUseCase>();
        services.AddScoped<GetAllItemsUseCase>();
        services.AddScoped<GetAllItemStocksUseCase>();

        return services;
    }
}