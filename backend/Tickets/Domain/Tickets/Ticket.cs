using FrituurApp.Shared.Domain;
using FrituurApp.Tickets.Domain.Tickets.Events;

namespace FrituurApp.Tickets.Domain.Tickets;

public sealed class Ticket : AggregateRoot<TicketId>
{
    private readonly List<TicketItem> _items = [];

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

    private Ticket(TicketId id) : base(id)
    {
    }

    public static Ticket Create(
        Guid orderId,
        Guid paymentId,
        int orderNumber,
        IEnumerable<TicketItem> items,
        DateTime createdAtUtc,
        TicketId? id = null
    )
    {
        ArgumentNullException.ThrowIfNull(items);

        Ticket ticket = new(id ?? EntityId.New<TicketId>())
        {
            OrderId = orderId,
            PaymentId = paymentId,
            OrderNumber = orderNumber,
            Status = TicketStatus.Waiting,
            CreatedAtUtc = EnsureUtc(createdAtUtc),
            Version = 0
        };

        ticket._items.AddRange(items.OrderBy(item => item.LineNumber));
        ticket.ValidateState();

        ticket.RaiseDomainEvent(new TicketCreated(ticket.Id, ticket.OrderId));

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

        RaiseDomainEvent(new TicketStatusChanged(Id, OrderId, Status, Version));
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

        RaiseDomainEvent(new TicketStatusChanged(Id, OrderId, Status, Version));
        return true;
    }

    public override void ValidateState()
    {
        if (OrderId == Guid.Empty)
            throw new TicketDomainException("A ticket needs an order id.");

        if (PaymentId == Guid.Empty)
            throw new TicketDomainException("A ticket needs a payment id.");

        if (OrderNumber <= 0)
            throw new TicketDomainException("The order number must be positive.");

        if (_items.Count == 0)
            throw new TicketDomainException("A ticket must contain at least one item.");

        if (_items.Select(item => item.LineNumber).Distinct().Count() != _items.Count)
            throw new TicketDomainException("Line numbers must be unique within a ticket.");
    }

    private static DateTime EnsureUtc(DateTime value)
    {
        if (value.Kind != DateTimeKind.Utc)
            throw new TicketDomainException("Times must be in UTC.");

        return value;
    }
}
