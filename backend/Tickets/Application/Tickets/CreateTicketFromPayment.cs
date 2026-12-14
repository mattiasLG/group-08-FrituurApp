using Aornis;
using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Shared.Exceptions;
using FrituurApp.Shared.Logging;
using FrituurApp.Tickets.Application.Contracts.Data;
using FrituurApp.Tickets.Application.Contracts.Ports;
using FrituurApp.Tickets.Domain.Tickets;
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
        Optional<Ticket> existing = await uow.Repo<ITicketRepository>().ByOrderId(input.OrderId, cancellationToken);

        // A redelivered message for the same payment must not create a second ticket.
        if (existing.HasValue)
        {
            if (existing.Value.PaymentId != input.PaymentId)
                throw new ConflictException($"Order '{input.OrderId}' already has a ticket for another payment.");

            return existing.Value.ToData();
        }

        Ticket ticket = Ticket.Create(
            input.OrderId,
            input.PaymentId,
            input.OrderNumber,
            input.Items.Select(ToTicketItem),
            timeProvider.GetUtcNow().UtcDateTime);

        await uow.Save<ITicketRepository>(ticket, cancellationToken);
        await uow.Do(cancellationToken);

        logger.LogTicketCreated(ticket.Id.Value, ticket.OrderId);

        return ticket.ToData();
    }

    private static TicketItem ToTicketItem(CreateTicketItemInput item) => TicketItem.Create(
        item.LineNumber,
        item.ProductId,
        item.NameNl,
        item.NameEn,
        item.Quantity,
        item.Portion,
        item.Extras,
        item.Without,
        item.Note);
}
