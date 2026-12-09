using Aornis;
using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Tickets.Application.Contracts.Data;
using FrituurApp.Tickets.Application.Tickets;
using Microsoft.AspNetCore.Mvc;

namespace FrituurApp.Tickets.Infrastructure.WebApi.Controllers.Tickets;

public sealed record GetTicketByIdRequest(
    [FromRoute] Guid Id,
    [FromServices] IUseCase<GetTicketByIdInput, Optional<TicketData>> UseCase
);
