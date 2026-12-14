using FrituurApp.Shared.Domain;
using FrituurApp.Tickets.Domain.Tickets.Events;

namespace FrituurApp.Tickets.Domain.Tickets;

/// <summary>A paid order as the kitchen sees it: Waiting → Preparing → Done.</summary>
public sealed class Ticket : AggregateRoot<TicketId>
{
    private readonly List<TicketItem> _items = [];
    public IReadOnlyList<TicketItem> Items => _items.AsReadOnly();

    public Guid OrderId { get; private set; }
    public Guid PaymentId { get; private set; }
    public int OrderNumber { get; private set; }
    public TicketStatus Status { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? StartedAtUtc { get; private set; }
    public DateTime? CompletedAtUtc { get; private set; }

    /// <summary>Raised on every status change; clients send it back to detect stale screens.</summary>
    public int Version { get; private set; }

    // Required by EF Core
    private Ticket() { }

    private Ticket(TicketId id) : base(id) { }

    public static Ticket Create(
        Guid orderId,
        Guid paymentId,
        int orderNumber,
        IEnumerable<TicketItem> items,
        DateTime createdAtUtc)
    {
        ArgumentNullException.ThrowIfNull(items);

        List<TicketItem> ticketItems = items.ToList();

        TicketAsserts.EnsureValidOrder(orderId, paymentId, orderNumber);
        TicketAsserts.EnsureHasItems(ticketItems);
        TicketAsserts.EnsureUniqueLineNumbers(ticketItems);

        Ticket ticket = new(EntityId.New<TicketId>())
        {
            OrderId = orderId,
            PaymentId = paymentId,
            OrderNumber = orderNumber,
            Status = TicketStatus.Waiting,
            CreatedAtUtc = TicketAsserts.EnsureUtc(createdAtUtc),
            Version = 0
        };

        ticket._items.AddRange(ticketItems.OrderBy(item => item.LineNumber));
        ticket.RaiseDomainEvent(new TicketCreated(ticket.Id, ticket.OrderId));

        return ticket;
    }

    /// <summary>Starts preparing. Returns false when the ticket was already being prepared.</summary>
    public bool Open(DateTime nowUtc)
    {
        if (Status == TicketStatus.Preparing)
            return false;

        TicketAsserts.EnsureCanBeOpened(Status);

        Status = TicketStatus.Preparing;
        StartedAtUtc = TicketAsserts.EnsureUtc(nowUtc);
        Version++;

        RaiseDomainEvent(new TicketStatusChanged(Id, OrderId, Status, Version));
        return true;
    }

    /// <summary>Finishes the ticket. Returns false when the ticket was already done.</summary>
    public bool Close(DateTime nowUtc)
    {
        if (Status == TicketStatus.Done)
            return false;

        TicketAsserts.EnsureCanBeClosed(Status);

        Status = TicketStatus.Done;
        CompletedAtUtc = TicketAsserts.EnsureUtc(nowUtc);
        Version++;

        RaiseDomainEvent(new TicketStatusChanged(Id, OrderId, Status, Version));
        return true;
    }

    public override void ValidateState()
    {
        TicketAsserts.EnsureValidOrder(OrderId, PaymentId, OrderNumber);
        TicketAsserts.EnsureHasItems(_items);
        TicketAsserts.EnsureUniqueLineNumbers(_items);
    }
}
