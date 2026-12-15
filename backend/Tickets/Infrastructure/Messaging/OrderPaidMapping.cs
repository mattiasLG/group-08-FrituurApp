using FrituurApp.Tickets.Application.UseCases.CreateTicketFromPayment;
using FrituurApp.Tickets.Shared.IntegrationEvents;

namespace FrituurApp.Tickets.Infrastructure.Messaging;

/// <summary>Translates the paid-order message into the command of the kitchen use case.</summary>
public static class OrderPaidMapping
{
    public static CreateTicketFromPaymentCommand ToCommand(OrderPaidIntegrationEvent message)
    {
        ArgumentNullException.ThrowIfNull(message);

        return new CreateTicketFromPaymentCommand(
            message.OrderId,
            message.PaymentId,
            message.OrderNumber,
            [.. (message.Items ?? []).Select(item => new CreateTicketItem(
                item.LineNumber,
                item.ProductId,
                item.NameNl,
                item.NameEn,
                item.Quantity,
                item.Portion,
                item.Extras ?? [],
                item.Without ?? [],
                item.Note))]
        );
    }
}
