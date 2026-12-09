using FrituurApp.Inventory.Infrastructure.WebApi.Controllers.Items;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace FrituurApp.Inventory.Infrastructure.WebApi;

public static class Routes
{
    public static IEndpointRouteBuilder MapInventoryRoutes(this IEndpointRouteBuilder app)
    {
        RouteGroupBuilder webApi = app.MapGroup("/api");

        webApi.MapItemRoutes();

        return app;
    }

    private static RouteGroupBuilder MapItemRoutes(this IEndpointRouteBuilder app)
    {
        RouteGroupBuilder items = app.MapGroup("/item-inventory")
            .WithTags("Inventory")
            .WithDescription("All endpoints related to managing the items in the inventory.");

        items.MapPost("/", AddItemController.Invoke)
            .WithName("AddItem")
            .WithDescription("Add an item to the inventory.");

        items.MapPut("/{ItemId:guid}", UpdateItemController.Invoke)
            .WithName("UpdateItem")
            .WithDescription("Update an item; omitted fields keep their value.");

        items.MapDelete("/{ItemId:guid}", DeleteItemController.Invoke)
            .WithName("DeleteItem")
            .WithDescription("Delete an item from the inventory.");

        items.MapGet("/", GetAllItemsController.Invoke)
            .WithName("GetAllItems")
            .WithDescription("Get all items in the inventory.");

        items.MapPost("increaseStock/{ItemId:guid}", IncreaseItemStockController.Invoke)
            .WithName("IncreaseItemStock")
            .WithDescription("Increase the stock of an item.");

        items.MapPost("decreaseStock/{ItemId:guid}", DecreaseItemStockController.Invoke)
            .WithName("DecreaseItemStock")
            .WithDescription("Decrease the stock of an item.");

        return items;
    }
}
