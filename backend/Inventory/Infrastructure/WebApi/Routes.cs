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
        RouteGroupBuilder movies = app.MapGroup("/item-inventory")
            .WithTags("Inventory")
            .WithDescription("All endpoints related to managing the items in the Inventory.");

        movies.MapPost("/",AddItemController.Invoke)
            .WithName("AddItem")
            .WithDescription("Adding item to inventory");

        movies.MapPut("/{ItemId:guid}",UpdateItemController.Invoke)
            .WithName("UpdateItem")
            .WithDescription("Update item in inventory");

        movies.MapDelete("/{ItemId:guid}",DeleteItemController.Invoke)
            .WithName("DeleteItem")
            .WithDescription("Delete item from inventory");

        movies.MapGet("/",GetAllItemsController.Invoke)
            .WithName("GetAllItem")
            .WithDescription("Get all items from inventory");

        movies.MapPost("increaseStock/{ItemId:guid}",IncreaseItemStockController.Invoke)
            .WithName("IncreaseItemStock")
            .WithDescription("Increases stock of item");

        movies.MapPost("decreaseStock/{ItemId:guid}",DecreaseItemStockController.Invoke)
            .WithName("DecreaseItemStock")
            .WithDescription("Decreases stock of item");

        return movies;
    }
}