using FrituurApp.Tickets.Application.Common;
using FrituurApp.Tickets.Application.DTOs;
using FrituurApp.Tickets.Application.Exceptions;
using FrituurApp.Tickets.Application.Ports;
using FrituurApp.Tickets.Domain.Enums;
using FrituurApp.Tickets.Domain.Exceptions;
using FrituurApp.Tickets.Domain.Repositories;

namespace FrituurApp.Tickets.Application.UseCases.CloseTicket;

public sealed class CloseTicketUseCase(
    ITicketRepository ticketRepository,
    ITicketStatusPublisher statusPublisher,
    TimeProvider timeProvider
)
{
    public async Task<TicketDto> HandleAsync(
        CloseTicketCommand command,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentNullException.ThrowIfNull(command);

        var ticket =
            await ticketRepository.GetByIdAsync(command.TicketId, cancellationToken)
            ?? throw new TicketNotFoundException(command.TicketId);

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

        await ticketRepository.UpdateAsync(ticket, cancellationToken);
        await statusPublisher.PublishStatusChangesAsync(ticket, cancellationToken);

        return ticket.ToDto();
    }
}
