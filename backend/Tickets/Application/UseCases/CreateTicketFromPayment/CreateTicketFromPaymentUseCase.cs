using FrituurApp.Tickets.Application.Common;
using FrituurApp.Tickets.Application.DTOs;
using FrituurApp.Tickets.Application.Exceptions;
using FrituurApp.Tickets.Domain.Entities;
using FrituurApp.Tickets.Application.Ports;
using FrituurApp.Tickets.Domain.ValueObjects;

namespace FrituurApp.Tickets.Application.UseCases.CreateTicketFromPayment;

public sealed class CreateTicketFromPaymentUseCase(
    ITicketsUnitOfWork unitOfWork,
    TimeProvider timeProvider
)
{
    public async Task<TicketDto> HandleAsync(
        CreateTicketFromPaymentCommand command,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentNullException.ThrowIfNull(command);

        var existing = await unitOfWork.GetTicketByOrderAsync(command.OrderId, cancellationToken);

        if (existing is not null)
        {
            if (existing.PaymentId != command.PaymentId)
            {
                throw new TicketConflictException(
                    $"Order '{command.OrderId}' already has a ticket for another payment."
                );
            }
            return existing.ToDto();
        }

        var items = command.Items.Select(item =>
            TicketItem.Create(
                item.LineNumber,
                item.ProductId,
                item.NameNl,
                item.NameEn,
                item.Quantity,
                item.Portion,
                item.Extras,
                item.Without,
                item.Note
            )
        );

        var ticket = Ticket.Create(
            command.OrderId,
            command.PaymentId,
            command.OrderNumber,
            items,
            timeProvider.GetUtcNow().UtcDateTime
        );

        await unitOfWork.AddTicketAsync(ticket, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        ticket.ClearDomainEvents();

        return ticket.ToDto();
    }
}
