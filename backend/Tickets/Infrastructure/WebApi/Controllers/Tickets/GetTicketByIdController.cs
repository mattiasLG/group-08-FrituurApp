using FrituurApp.Shared.Exceptions;
using FrituurApp.Tickets.Application.Contracts.Data;
using FrituurApp.Tickets.Application.Tickets;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;

namespace FrituurApp.Tickets.Infrastructure.WebApi.Controllers.Tickets;

public static class GetTicketByIdController
{
    public static async Task<Ok<TicketData>> Invoke(
        [AsParameters] GetTicketByIdRequest request,
        CancellationToken cancellationToken
    )
    {
        TicketData ticket = (await request.UseCase.Execute(new GetTicketByIdInput(request.Id), cancellationToken))
            .OrElseThrow(() => new NotFoundException($"Ticket {request.Id} was not found."));

        return TypedResults.Ok(ticket);
    }
}
