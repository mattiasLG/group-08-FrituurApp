using FrituurApp.Payments.Infrastructure.WebApi.Controllers.Payment;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace FrituurApp.Payments.Infrastructure.WebApi;

public static class Routes
{
    public static IEndpointRouteBuilder MapRoutes(this IEndpointRouteBuilder app)
    {
        RouteGroupBuilder webApi = app.MapGroup("/api");

        webApi.MapPaymentRoutes();

        return app;
    }

    private static RouteGroupBuilder MapPaymentRoutes(this IEndpointRouteBuilder app)
    {
        RouteGroupBuilder payments = app.MapGroup("/Payment")
            .WithTags("Payments")
            .WithDescription("All endpoints related to managing customer orders.");

        payments.MapGet("/", GetAllPaymentsController.Invoke)
            .WithName("GetAllPayments")
            .WithDescription("Get all payments");

        payments.MapGet("/{PaymentId:guid}", GetPaymentByIdController.Invoke)
            .WithName("GetPaymentById")
            .WithDescription("Get payment by id");

        payments.MapGet("/order/{OrderId:guid}", GetPaymentByOrderIdController.Invoke)
            .WithName("GetPaymentByOrderId")
            .WithDescription("Get payment by Orderid");

        return payments;
    }
}
