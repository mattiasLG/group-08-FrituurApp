using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Tickets.Domain.Entities;
using FrituurApp.Tickets.Domain.Repositories;
using FrituurApp.Tickets.Application.Common;
using FrituurApp.Tickets.Application.DTOs;
using FrituurApp.Tickets.Application.Exceptions;
using FrituurApp.Tickets.Application.Ports;
using FrituurApp.Tickets.Domain.Enums;
using FrituurApp.Tickets.Domain.Exceptions;

namespace FrituurApp.Tickets.Application.UseCases.OpenTicket;

public sealed class OpenTicketUseCase(
    ITicketsUnitOfWork unitOfWork,
    TimeProvider timeProvider
) : IUseCase<OpenTicketCommand, TicketDto>
{
    public async Task<TicketDto> Execute(
        OpenTicketCommand command,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentNullException.ThrowIfNull(command);

        var ticket =
            (await unitOfWork.Repo<ITicketRepository>().ById(new TicketId(command.TicketId), cancellationToken))
                .OrElseThrow(() => new TicketNotFoundException(command.TicketId));

        if (ticket.Status == TicketStatus.Preparing)
            return ticket.ToDto();

        if (ticket.Version != command.ExpectedVersion)
        {
            throw new TicketConflictException(
                $"Ticket {ticket.Id} has version {ticket.Version}, not {command.ExpectedVersion}."
            );
        }

        try
        {
            ticket.Open(timeProvider.GetUtcNow().UtcDateTime);
        }
        catch (TicketDomainException ex)
        {
            throw new TicketConflictException(ex.Message);
        }

        await unitOfWork.Save<ITicketRepository>(ticket, cancellationToken);
        await unitOfWork.Do(cancellationToken);

        return ticket.ToDto();
    }
}
