using FrituurApp.Tickets.Application.Contracts.Data;
using FrituurApp.Tickets.Application.Tickets;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;

namespace FrituurApp.Tickets.Infrastructure.WebApi.Controllers.Tickets;

public static class GetActiveTicketsController
{
    public static async Task<Ok<IReadOnlyList<TicketData>>> Invoke(
        [AsParameters] GetActiveTicketsRequest request
    )
    {
        IReadOnlyList<TicketData> tickets = await request.UseCase.Execute(new GetActiveTicketsInput());

        return TypedResults.Ok(tickets);
    }
}
