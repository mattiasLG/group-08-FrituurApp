using FrituurApp.Tickets.Application.Contracts.Data;
using FrituurApp.Tickets.Application.Tickets;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;

namespace FrituurApp.Tickets.Infrastructure.WebApi.Controllers.Tickets;

public static class GetTicketByIdController
{
    public static async Task<Ok<TicketData>> Invoke(
        [AsParameters] GetTicketByIdRequest request
    )
    {
        TicketData ticket = await request.UseCase.Execute(new GetTicketByIdInput(request.Id));

        return TypedResults.Ok(ticket);
    }
}
