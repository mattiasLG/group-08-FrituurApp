using FrituurApp.Orders.Infrastructure.WebApi.Controllers.Order;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace FrituurApp.Orders.Infrastructure.WebApi;


public static class Routes
{
    public static IEndpointRouteBuilder MapRoutes(this IEndpointRouteBuilder app)
    {
        RouteGroupBuilder webApi = app.MapGroup("/api");

        webApi.MapOrderRoutes();

        return app;
    }

    private static RouteGroupBuilder MapOrderRoutes(this IEndpointRouteBuilder app)
    {
        RouteGroupBuilder orders = app.MapGroup("/order")
            .WithTags("Orders")
            .WithDescription("All endpoints related to managing customer orders.");

        orders.MapPost("/", CreateOrderController.Invoke)
            .WithName("CreateOrder")
            .WithDescription("Creates a new order.");

        orders.MapPut("/{OrderId:guid}", UpdateOrderController.Invoke)
            .WithName("UpdateOrder")
            .WithDescription("Updates the details of an existing order.");

        orders.MapDelete("/{OrderId:guid}", DeleteOrderController.Invoke)
            .WithName("DeleteOrder")
            .WithDescription("Deletes an existing order.");

        orders.MapGet("/", GetAllOrdersController.Invoke)
            .WithName("GetAllOrders")
            .WithDescription("Retrieves all orders.");

        orders.MapGet("/{OrderId:guid}", GetOrderByIdController.Invoke)
            .WithName("GetOrderById")
            .WithDescription("Retrieves a specific order by its unique identifier.");

        return orders;
    }
}
