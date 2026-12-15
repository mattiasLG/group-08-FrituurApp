using FrituurApp.Tickets.Infrastructure.WebApi.Controllers.Tickets;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace FrituurApp.Tickets.Infrastructure.WebApi;

public static class Routes
{
    public static IEndpointRouteBuilder MapTicketsRoutes(
        this IEndpointRouteBuilder app,
        bool includeDevelopmentRoutes
    )
    {
        RouteGroupBuilder tickets = app.MapGroup("/api/kitchen/tickets")
            .WithTags("Kitchen")
            .WithDescription("All endpoints the kitchen screen uses to follow and handle tickets.");

        tickets.MapGet("/", GetActiveTicketsController.Invoke)
            .WithName("GetActiveTickets")
            .WithDescription("Get the waiting and preparing tickets");

        tickets.MapGet("/{id:guid}", GetTicketByIdController.Invoke)
            .WithName("GetTicketById")
            .WithDescription("Get one ticket");

        tickets.MapPost("/{id:guid}/open", OpenTicketController.Invoke)
            .WithName("OpenTicket")
            .WithDescription("Start preparing a ticket");

        tickets.MapPost("/{id:guid}/close", CloseTicketController.Invoke)
            .WithName("CloseTicket")
            .WithDescription("Mark a ticket as done");

        if (includeDevelopmentRoutes)
        {
            tickets.MapPost("/dev/simulate", SimulateTicketController.Invoke)
                .WithName("SimulateTicket")
                .WithDescription("Development only: create a demo ticket");
        }

        return app;
    }
}
