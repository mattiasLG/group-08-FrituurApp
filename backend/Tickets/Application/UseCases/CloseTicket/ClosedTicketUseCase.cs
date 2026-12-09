using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Tickets.Domain.Entities;
using FrituurApp.Tickets.Domain.Repositories;
using FrituurApp.Tickets.Application.Common;
using FrituurApp.Tickets.Application.DTOs;
using FrituurApp.Tickets.Application.Exceptions;
using FrituurApp.Tickets.Application.Ports;
using FrituurApp.Tickets.Domain.Enums;
using FrituurApp.Tickets.Domain.Exceptions;

namespace FrituurApp.Tickets.Application.UseCases.CloseTicket;

public sealed class CloseTicketUseCase(
    ITicketsUnitOfWork unitOfWork,
    TimeProvider timeProvider
) : IUseCase<CloseTicketCommand, TicketDto>
{
    public async Task<TicketDto> Execute(
        CloseTicketCommand command,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentNullException.ThrowIfNull(command);

        var ticket =
            (await unitOfWork.Repo<ITicketRepository>().ById(new TicketId(command.TicketId), cancellationToken))
                .OrElseThrow(() => new TicketNotFoundException(command.TicketId));

        if (ticket.Status == TicketStatus.Done)
            return ticket.ToDto();

        if (ticket.Version != command.ExpectedVersion)
        {
            throw new TicketConflictException(
                $"Ticket {ticket.Id} has version {ticket.Version}, not {command.ExpectedVersion}."
            );
        }

        try
        {
            ticket.Close(timeProvider.GetUtcNow().UtcDateTime);
        }
        catch (TicketDomainException exception)
        {
            throw new TicketConflictException(exception.Message);
        }

        await unitOfWork.Save<ITicketRepository>(ticket, cancellationToken);
        await unitOfWork.Do(cancellationToken);

        return ticket.ToDto();
    }
}
