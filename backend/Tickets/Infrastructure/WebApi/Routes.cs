using FrituurApp.Tickets.Infrastructure.WebApi.Controllers.Tickets;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace FrituurApp.Tickets.Infrastructure.WebApi;

public static class Routes
{
    public static IEndpointRouteBuilder MapTicketsRoutes(this IEndpointRouteBuilder app, bool includeDevelopmentRoutes)
    {
        RouteGroupBuilder webApi = app.MapGroup("/api");

        webApi.MapKitchenTicketRoutes(includeDevelopmentRoutes);

        return app;
    }

    private static RouteGroupBuilder MapKitchenTicketRoutes(this IEndpointRouteBuilder app, bool includeDevelopmentRoutes)
    {
        RouteGroupBuilder tickets = app.MapGroup("/kitchen/tickets")
            .WithTags("Kitchen")
            .WithDescription("All endpoints used by the kitchen screen.");

        tickets.MapGet("/", GetActiveTicketsController.Invoke)
            .WithName("GetActiveTickets")
            .WithDescription("Get all tickets that are waiting or being prepared.");

        tickets.MapGet("/{id:guid}", GetTicketByIdController.Invoke)
            .WithName("GetTicketById")
            .WithDescription("Get a single ticket.");

        tickets.MapPost("/{id:guid}/open", OpenTicketController.Invoke)
            .WithName("OpenTicket")
            .WithDescription("Start preparing a ticket. Returns 409 when the version is stale.");

        tickets.MapPost("/{id:guid}/close", CloseTicketController.Invoke)
            .WithName("CloseTicket")
            .WithDescription("Finish a ticket. Returns 409 when the version is stale.");

        if (includeDevelopmentRoutes)
        {
            tickets.MapPost("/dev/simulate", SimulateTicketController.Invoke)
                .WithName("SimulateTicket")
                .WithDescription("Development only: create a demo ticket.");
        }

        return tickets;
    }
}
