using FrituurApp.Orders.Infrastructure.WebApi.Controllers.Catalog;
using FrituurApp.Orders.Infrastructure.WebApi.Controllers.Orders;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace FrituurApp.Orders.Infrastructure.WebApi;

public static class Routes
{
    public static IEndpointRouteBuilder MapOrdersRoutes(this IEndpointRouteBuilder app)
    {
        RouteGroupBuilder webApi = app.MapGroup("/api");

        webApi.MapOrderRoutes();
        webApi.MapCatalogRoutes();

        return app;
    }

    private static RouteGroupBuilder MapOrderRoutes(this IEndpointRouteBuilder app)
    {
        RouteGroupBuilder orders = app.MapGroup("/orders")
            .WithTags("Orders")
            .WithDescription("All endpoints related to placing and following up orders.");

        orders.MapGet("/", GetAllOrdersController.Invoke)
            .WithName("GetAllOrders")
            .WithDescription("Get all orders.");

        orders.MapGet("/{orderId:guid}", GetOrderDetailsController.Invoke)
            .WithName("GetOrderDetails")
            .WithDescription("Get the details of an order.");

        orders.MapGet("/{orderId:guid}/status", GetOrderStatusController.Invoke)
            .WithName("GetOrderStatus")
            .WithDescription("Get the status of an order.");

        orders.MapPost("/", PlaceOrderController.Invoke)
            .WithName("PlaceOrder")
            .WithDescription("Place a new order.");

        orders.MapPatch("/{orderId:guid}/status", UpdateOrderStatusController.Invoke)
            .WithName("UpdateOrderStatus")
            .WithDescription("Change the status of an order.");

        return orders;
    }

    private static RouteGroupBuilder MapCatalogRoutes(this IEndpointRouteBuilder app)
    {
        RouteGroupBuilder catalog = app.MapGroup("/catalog")
            .WithTags("Catalog")
            .WithDescription("The items customers can order.");

        catalog.MapGet("/", GetCatalogController.Invoke)
            .WithName("GetCatalog")
            .WithDescription("Get all items with their price, allergens and availability.");

        return catalog;
    }
}
