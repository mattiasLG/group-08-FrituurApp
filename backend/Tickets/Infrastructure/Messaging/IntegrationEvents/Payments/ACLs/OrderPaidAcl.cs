using FrituurApp.Tickets.Application.Tickets;
using FrituurApp.Tickets.Shared.IntegrationEvents;

namespace FrituurApp.Tickets.Infrastructure.Messaging.IntegrationEvents.Payments.ACLs;

/// <summary>Translates the message of the payment flow into the input of the kitchen use case.</summary>
public static class OrderPaidAcl
{
    public static CreateTicketFromPaymentInput ToInput(OrderPaidIntegrationEvent message)
    {
        ArgumentNullException.ThrowIfNull(message);

        return new CreateTicketFromPaymentInput(
            OrderId: message.OrderId,
            PaymentId: message.PaymentId,
            OrderNumber: message.OrderNumber,
            Items: [.. (message.Items ?? []).Select(ToItemInput)]
        );
    }

    private static CreateTicketItemInput ToItemInput(OrderPaidItem item) => new(
        LineNumber: item.LineNumber,
        ProductId: item.ProductId,
        NameNl: item.NameNl,
        NameEn: item.NameEn,
        Quantity: item.Quantity,
        Portion: item.Portion,
        Extras: item.Extras ?? [],
        Without: item.Without ?? [],
        Note: item.Note
    );
}
