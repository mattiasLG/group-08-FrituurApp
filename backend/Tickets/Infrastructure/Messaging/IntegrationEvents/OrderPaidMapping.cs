using FrituurApp.Tickets.Application.Tickets;
using FrituurApp.Tickets.Shared.IntegrationEvents;

namespace FrituurApp.Tickets.Infrastructure.Messaging.IntegrationEvents;

/// <summary>Translates the paid-order message into the input of the kitchen use case.</summary>
public static class OrderPaidMapping
{
    public static CreateTicketFromPaymentInput ToInput(OrderPaidIntegrationEvent message)
    {
        ArgumentNullException.ThrowIfNull(message);

        return new CreateTicketFromPaymentInput(
            message.OrderId,
            message.PaymentId,
            message.OrderNumber,
            [.. (message.Items ?? []).Select(item => new CreateTicketItemInput(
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
