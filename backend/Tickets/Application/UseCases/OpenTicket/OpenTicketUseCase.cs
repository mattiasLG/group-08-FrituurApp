using FrituurApp.Tickets.Application.Common;
using FrituurApp.Tickets.Application.DTOs;
using FrituurApp.Tickets.Application.Exceptions;
using FrituurApp.Tickets.Application.Ports;
using FrituurApp.Tickets.Domain.Enums;
using FrituurApp.Tickets.Domain.Exceptions;
using FrituurApp.Tickets.Domain.Repositories;

namespace FrituurApp.Tickets.Application.UseCases.OpenTicket;

public sealed class OpenTicketUseCase(
    ITicketRepository ticketRepository,
    ITicketStatusPublisher ticketStatusPublisher,
    TimeProvider timeProvider
)
{
    public async Task<TicketDto> HandleAsync(
        OpenTicketCommand command,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentNullException.ThrowIfNull(command);

        var ticket =
            await ticketRepository.GetByIdAsync(command.TicketId, cancellationToken)
            ?? throw new TicketNotFoundException(command.TicketId);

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

        await ticketRepository.UpdateAsync(ticket, cancellationToken);
        await ticketStatusPublisher.PublishStatusChangesAsync(ticket, cancellationToken);

        return ticket.ToDto();
    }
}
