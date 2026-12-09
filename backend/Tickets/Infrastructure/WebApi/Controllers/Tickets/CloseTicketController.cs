using FrituurApp.Tickets.Application.Contracts.Data;
using FrituurApp.Tickets.Application.Tickets;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;

namespace FrituurApp.Tickets.Infrastructure.WebApi.Controllers.Tickets;

public static class CloseTicketController
{
    public static async Task<Ok<TicketData>> Invoke(
        [AsParameters] CloseTicketRequest request,
        CancellationToken cancellationToken
    )
    {
        TicketData ticket = await request.UseCase.Execute(
            new CloseTicketInput(request.Id, request.Body.ExpectedVersion),
            cancellationToken);

        return TypedResults.Ok(ticket);
    }
}
