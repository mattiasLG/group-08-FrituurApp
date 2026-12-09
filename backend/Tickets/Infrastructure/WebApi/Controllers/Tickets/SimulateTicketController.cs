using FrituurApp.Tickets.Application.Contracts.Data;
using FrituurApp.Tickets.Application.Tickets;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;

namespace FrituurApp.Tickets.Infrastructure.WebApi.Controllers.Tickets;

/// <summary>Development only: creates a demo ticket as if an order had been paid.</summary>
public static class SimulateTicketController
{
    public static async Task<Ok<TicketData>> Invoke(
        [AsParameters] SimulateTicketRequest request,
        CancellationToken cancellationToken
    )
    {
        CreateTicketFromPaymentInput input = new(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Random.Shared.Next(100, 1000),
            [
                new CreateTicketItemInput(1, Guid.NewGuid(), "Verse frietjes", "Belgian fries", 2, "large", [], [], null),
                new CreateTicketItemInput(2, Guid.NewGuid(), "Dorvé cheeseburger", "Dorvé cheeseburger", 1, null, [], ["Sla"], null),
                new CreateTicketItemInput(3, Guid.NewGuid(), "Bicky burger", "Bicky burger", 1, null, [], ["Krokante uitjes"], null),
            ]
        );

        TicketData ticket = await request.UseCase.Execute(input, cancellationToken);

        return TypedResults.Ok(ticket);
    }
}
