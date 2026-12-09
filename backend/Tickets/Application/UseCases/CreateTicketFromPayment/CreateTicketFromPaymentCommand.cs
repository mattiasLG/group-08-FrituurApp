namespace FrituurApp.Tickets.Application.UseCases.CreateTicketFromPayment;

public sealed record CreateTicketFromPaymentCommand(
    Guid OrderId,
    Guid PaymentId,
    int OrderNumber,
    IReadOnlyList<CreateTicketItem> Items
);
