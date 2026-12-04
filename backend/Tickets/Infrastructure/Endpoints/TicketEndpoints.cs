using FrituurApp.Tickets.Application.DTOs;
using FrituurApp.Tickets.Application.Exceptions;
using FrituurApp.Tickets.Application.UseCases.CloseTicket;
using FrituurApp.Tickets.Application.UseCases.CreateTicketFromPayment;
using FrituurApp.Tickets.Application.UseCases.GetActiveTickets;
using FrituurApp.Tickets.Application.UseCases.GetTicketById;
using FrituurApp.Tickets.Application.UseCases.OpenTicket;
using FrituurApp.Tickets.Domain.Exceptions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace FrituurApp.Tickets.Infrastructure.Endpoints;

public static class TicketEndpoints
{
    public static IEndpointRouteBuilder MapTicketEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/kitchen/tickets").WithTags("Kitchen");

        group.MapGet("/", async (
            GetActiveTicketsUseCase useCase,
            CancellationToken cancellationToken) =>
        {
            var tickets = await useCase.HandleAsync(new GetActiveTicketsQuery(), cancellationToken);
            return Results.Ok(tickets);
        });

        group.MapGet("/{id:guid}", (
            Guid id,
            GetTicketByIdUseCase useCase,
            CancellationToken cancellationToken) => 
            HandleAsync(() => useCase.HandleAsync(new GetTicketByIdQuery(id), cancellationToken))
        );


        group.MapPost("/{id:guid}/open", (
            Guid id,
            ChangeTicketStatusRequest request,
            OpenTicketUseCase useCase,
            CancellationToken cancellationToken) => 
            HandleAsync(() => useCase.HandleAsync(new OpenTicketCommand(id, request.ExpectedVersion), cancellationToken))
        );

        group.MapPost("/{id:guid}/close", (
            Guid id,
            ChangeTicketStatusRequest request,
            CloseTicketUseCase useCase,
            CancellationToken cancellationToken) =>
            HandleAsync(() => useCase.HandleAsync(new CloseTicketCommand(id, request.ExpectedVersion), cancellationToken))
        );

        var environment = endpoints.ServiceProvider.GetRequiredService<IHostEnvironment>();
        if (environment.IsDevelopment())
        {
            group.MapPost("/dev/simulate", (
                CreateTicketFromPaymentUseCase useCase,
                CancellationToken cancellationToken) =>
                HandleAsync(() => useCase.HandleAsync(CreateDemoCommand(), cancellationToken))
            );
        }

        return endpoints;
    }

    private static async Task<IResult> HandleAsync(Func<Task<TicketDto>> action)
    {
        try
        {
            return Results.Ok(await action());
        }
        catch (TicketNotFoundException ex)
        {
            return Results.Problem(ex.Message, statusCode: StatusCodes.Status404NotFound);
        }
        catch (TicketConflictException ex)
        {
            return Results.Problem(ex.Message, statusCode: StatusCodes.Status409Conflict);
        }
        catch (TicketDomainException ex)
        {
            return Results.Problem(ex.Message, statusCode: StatusCodes.Status400BadRequest);
        }
    }

    private static CreateTicketFromPaymentCommand CreateDemoCommand()
    {
        return new CreateTicketFromPaymentCommand(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Random.Shared.Next(100, 1000),
            [
                new CreateTicketItem(1, Guid.NewGuid(), "Verse frietjes", "Belgian fries", 2, "large", [], [], null),
                new CreateTicketItem(2, Guid.NewGuid(), "Dorvé cheeseburger", "Dorvé cheeseburger", 1, null, [], ["Sla"], null),
                new CreateTicketItem(3, Guid.NewGuid(), "Bicky burger", "Bicky burger", 1, null, [], ["Krokante uitjes"], null),
            ]
        );
    }
}