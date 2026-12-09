using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Shared.Exceptions;
using FrituurApp.Shared.Logging;
using FrituurApp.Tickets.Application.Contracts.Data;
using FrituurApp.Tickets.Application.Contracts.Ports;
using FrituurApp.Tickets.Domain.Tickets;
using FrituurApp.Tickets.Domain.Tickets.ValueObjects;
using Microsoft.Extensions.Logging;

namespace FrituurApp.Tickets.Application.Tickets;

/// <summary>Creates the kitchen ticket for a paid order. Idempotent per order and payment.</summary>
public sealed class CreateTicketFromPayment(
    ITicketsUnitOfWork uow,
    TimeProvider timeProvider,
    ILogger<CreateTicketFromPayment> logger
) : IUseCase<CreateTicketFromPaymentInput, TicketData>
{
    public async Task<TicketData> Execute(CreateTicketFromPaymentInput input, CancellationToken cancellationToken = default)
    {
        Ticket? existing = await uow.Repo<ITicketRepository>().ByOrderId(input.OrderId, cancellationToken);

        if (existing is not null)
        {
            if (existing.PaymentId != input.PaymentId)
                throw new ConflictException($"Order '{input.OrderId}' already has a ticket for another payment.");

            return existing.ToData();
        }

        IEnumerable<TicketItem> items = input.Items.Select(item => TicketItem.Create(
            item.LineNumber,
            item.ProductId,
            item.NameNl,
            item.NameEn,
            item.Quantity,
            item.Portion,
            item.Extras,
            item.Without,
            item.Note
        ));

        Ticket ticket = Ticket.Create(
            input.OrderId,
            input.PaymentId,
            input.OrderNumber,
            items,
            timeProvider.GetUtcNow().UtcDateTime
        );

        await uow.Save<ITicketRepository>(ticket, cancellationToken);
        await uow.Do(cancellationToken);

        logger.LogTicketCreated(ticket.Id.Value, ticket.OrderId);

        return ticket.ToData();
    }
}
