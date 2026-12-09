using FrituurApp.Tickets.Domain.Enums;
using FrituurApp.Tickets.Domain.Events;
using FrituurApp.Tickets.Domain.Exceptions;
using FrituurApp.Tickets.Domain.ValueObjects;
using FrituurApp.Shared.Domain;


namespace FrituurApp.Tickets.Domain.Entities;

public sealed class Ticket : AggregateRoot<TicketId>
{
    private readonly List<TicketItem> _items = new();

    public Guid OrderId { get; private set; }
    public Guid PaymentId { get; private set; }

    public int OrderNumber { get; private set; }

    public IReadOnlyList<TicketItem> Items => _items.AsReadOnly();

    public TicketStatus Status { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? StartedAtUtc { get; private set; }
    public DateTime? CompletedAtUtc { get; private set; }

    public int Version { get; private set; }

    private Ticket()
    {
    }

    private Ticket(TicketId id) : base(id) { }

    public static Ticket Create(
        Guid orderId,
        Guid paymentId,
        int orderNumber,
        IEnumerable<TicketItem> items,
        DateTime createdAtUtc)
    {
        ArgumentNullException.ThrowIfNull(items);

        if (orderId == Guid.Empty)
            throw new TicketDomainException("A ticket needs an order id.");

        if (paymentId == Guid.Empty)
            throw new TicketDomainException("A ticket needs a payment id.");

        if (orderNumber <= 0)
            throw new TicketDomainException("The order number must be positive.");

        var itemList = items.ToList();

        if (itemList.Count == 0)
            throw new TicketDomainException("A ticket must contain at least one item.");

        if (itemList.Select(item => item.LineNumber).Distinct().Count() != itemList.Count)
            throw new TicketDomainException("Line numbers must be unique within a ticket.");

        var ticket = new Ticket(EntityId.New<TicketId>())
        {
            OrderId = orderId,
            PaymentId = paymentId,
            OrderNumber = orderNumber,
            Status = TicketStatus.Waiting,
            CreatedAtUtc = EnsureUtc(createdAtUtc),
            Version = 0
        };

        ticket._items.AddRange(itemList.OrderBy(item => item.LineNumber));
        ticket.RaiseDomainEvent(new TicketCreatedEvent(ticket.Id.Value, ticket.OrderId));

        return ticket;
    }

    public bool Open(DateTime nowUtc)
    {
        if (Status == TicketStatus.Preparing)
            return false;

        if (Status == TicketStatus.Done)
            throw new TicketDomainException("A finished ticket cannot be opened again.");

        Status = TicketStatus.Preparing;
        StartedAtUtc = EnsureUtc(nowUtc);
        Version++;

        RaiseDomainEvent(new TicketStatusChangedEvent(Id.Value, OrderId, Status, Version));
        return true;
    }

    public bool Close(DateTime nowUtc)
    {
        if (Status == TicketStatus.Done)
            return false;

        if (Status == TicketStatus.Waiting)
            throw new TicketDomainException("A waiting ticket must be opened before it can be closed.");

        Status = TicketStatus.Done;
        CompletedAtUtc = EnsureUtc(nowUtc);
        Version++;

        RaiseDomainEvent(new TicketStatusChangedEvent(Id.Value, OrderId, Status, Version));
        return true;
    }

    public override void ValidateState()
    {
        if (OrderId == Guid.Empty || PaymentId == Guid.Empty || OrderNumber <= 0 || _items.Count == 0)
            throw new TicketDomainException("Invalid ticket state.");
    }

    public static DateTime EnsureUtc(DateTime nowUtc)
    {
        if (nowUtc.Kind != DateTimeKind.Utc)
            throw new TicketDomainException("Times must be in UTC.");
        return nowUtc;
    }
}
