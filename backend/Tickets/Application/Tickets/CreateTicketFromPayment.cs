using Aornis;
using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Tickets.Application.Contracts.Data;
using FrituurApp.Tickets.Application.Contracts.Ports;
using FrituurApp.Tickets.Domain.Tickets;

namespace FrituurApp.Tickets.Application.Tickets;

public sealed class CreateTicketFromPayment(
    ITicketsUnitOfWork uow,
    TimeProvider timeProvider
) : IUseCase<CreateTicketFromPaymentInput, TicketData>
{
    public async Task<TicketData> Execute(CreateTicketFromPaymentInput input)
    {
        ArgumentNullException.ThrowIfNull(input);

        ITicketRepository repo = uow.Repo<ITicketRepository>();

        // Idempotent: the same paid order can be delivered more than once.
        Optional<Ticket> existing = await repo.ByOrderId(input.OrderId);
        if (existing.HasValue)
        {
            if (existing.Value.PaymentId != input.PaymentId)
                throw new TicketConflictException(
                    $"Order '{input.OrderId}' already has a ticket for another payment."
                );

            return existing.Value.ToData();
        }

        Ticket ticket = Ticket.Create(
            input.OrderId,
            input.PaymentId,
            input.OrderNumber,
            input.Items.Select(item => TicketItem.Create(
                item.LineNumber,
                item.ProductId,
                item.NameNl,
                item.NameEn,
                item.Quantity,
                item.Portion,
                item.Extras,
                item.Without,
                item.Note
            )),
            timeProvider.GetUtcNow().UtcDateTime
        );

        await uow.Save<ITicketRepository>(ticket);
        await uow.Do();

        return ticket.ToData();
    }
}
