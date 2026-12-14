namespace FrituurApp.Tickets.Domain.Tickets;

/// <summary>Business rules of a kitchen ticket. Every broken rule throws a <see cref="TicketDomainException"/>.</summary>
public static class TicketAsserts
{
    public static void EnsureValidOrder(Guid orderId, Guid paymentId, int orderNumber)
    {
        if (orderId == Guid.Empty)
            throw new TicketDomainException("A ticket needs an order id.");

        if (paymentId == Guid.Empty)
            throw new TicketDomainException("A ticket needs a payment id.");

        if (orderNumber <= 0)
            throw new TicketDomainException("The order number must be positive.");
    }

    public static void EnsureHasItems(IReadOnlyCollection<TicketItem> items)
    {
        if (items.Count == 0)
            throw new TicketDomainException("A ticket must contain at least one item.");

        if (items.Any(item => item is null))
            throw new TicketDomainException("Ticket items cannot contain null.");
    }

    public static void EnsureUniqueLineNumbers(IReadOnlyCollection<TicketItem> items)
    {
        if (items.Select(item => item.LineNumber).Distinct().Count() != items.Count)
            throw new TicketDomainException("Line numbers must be unique within a ticket.");
    }

    public static void EnsureValidItem(int lineNumber, Guid productId, string nameNl, int quantity)
    {
        if (lineNumber <= 0)
            throw new TicketDomainException("A line number must be positive.");

        if (productId == Guid.Empty)
            throw new TicketDomainException("A ticket item needs a product id.");

        if (string.IsNullOrWhiteSpace(nameNl))
            throw new TicketDomainException("A ticket item needs a Dutch name.");

        if (quantity <= 0)
            throw new TicketDomainException("The quantity must be positive.");
    }

    public static void EnsureCanBeOpened(TicketStatus status)
    {
        if (status == TicketStatus.Done)
            throw new TicketDomainException("A finished ticket cannot be opened again.");
    }

    public static void EnsureCanBeClosed(TicketStatus status)
    {
        if (status == TicketStatus.Waiting)
            throw new TicketDomainException("A waiting ticket must be opened before it can be closed.");
    }

    public static DateTime EnsureUtc(DateTime value)
    {
        if (value.Kind != DateTimeKind.Utc)
            throw new TicketDomainException("Times must be in UTC.");

        return value;
    }
}
