using FrituurApp.Payments.Infrastructure.WebApi.Controllers.Payments;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace FrituurApp.Payments.Infrastructure.WebApi;

public static class Routes
{
    public static IEndpointRouteBuilder MapPaymentsRoutes(this IEndpointRouteBuilder app)
    {
        RouteGroupBuilder webApi = app.MapGroup("/api");

        webApi.MapPaymentRoutes();

        return app;
    }

    private static RouteGroupBuilder MapPaymentRoutes(this IEndpointRouteBuilder app)
    {
        RouteGroupBuilder payments = app.MapGroup("/payments")
            .WithTags("Payments")
            .WithDescription("Create and process payments for orders.");

        payments.MapPost("/", MakePaymentController.Invoke)
            .WithName("MakePayment")
            .WithDescription("Create a pending payment for an order.");

        payments.MapGet("/{id:guid}", GetPaymentController.Invoke)
            .WithName("GetPayment")
            .WithDescription("Get the public status and amount of a payment.");

        payments.MapPost("/{id:guid}/process", ProcessPaymentController.Invoke)
            .WithName("ProcessPayment")
            .WithDescription("Charge a pending payment. Returns 409 when it was already processed.");

        return payments;
    }
}
