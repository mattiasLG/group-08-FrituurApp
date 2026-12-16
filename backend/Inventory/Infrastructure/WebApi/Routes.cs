using FrituurApp.Inventory.Infrastructure.WebApi.Controllers;
using FrituurApp.Inventory.Infrastructure.WebApi.Controllers.Item;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace FrituurApp.Inventory.Infrastructure.WebApi;

public static class Routes
{
    public static IEndpointRouteBuilder MapRoutes(this IEndpointRouteBuilder app)
    {
        RouteGroupBuilder webApi = app.MapGroup("/api");

        webApi.MapItemRoutes();

        return app;
    }

    private static RouteGroupBuilder MapItemRoutes(this IEndpointRouteBuilder app)
    {
        RouteGroupBuilder items = app.MapGroup("/item-inventory")
            .WithTags("Inventory")
            .WithDescription("All endpoints related to managing the items in the Inventory.");

        items.MapPost("/", AddItemController.Invoke)
            .WithName("AddItem")
            .WithDescription("Adding item to inventory");

        items.MapPut("/{ItemId:guid}", UpdateItemController.Invoke)
            .WithName("UpdateItem")
            .WithDescription("Update item in inventory");

        items.MapDelete("/{ItemId:guid}", DeleteItemController.Invoke)
            .WithName("DeleteItem")
            .WithDescription("Delete item from inventory");

        items.MapGet("/", GetAllItemsController.Invoke)
            .WithName("GetAllItem")
            .WithDescription("Get all items from inventory");

        items.MapPost("increaseStock/{ItemId:guid}", IncreaseItemStockController.Invoke)
            .WithName("IncreaseItemStock")
            .WithDescription("Increases stock of item");

        items.MapPost("decreaseStock/{ItemId:guid}", DecreaseItemStockController.Invoke)
            .WithName("DecreaseItemStock")
            .WithDescription("Decreases stock of item");

        return items;
    }
}