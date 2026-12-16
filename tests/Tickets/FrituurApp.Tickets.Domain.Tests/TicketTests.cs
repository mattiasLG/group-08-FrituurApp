using FrituurApp.Tickets.Domain.Tickets;
using FrituurApp.Tickets.Domain.Tickets.Events;

namespace FrituurApp.Tickets.Domain.Tests;

public sealed class TicketTests
{
    private static readonly DateTime Created =
        new(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc);

    private static TicketItem Item(int line = 1) =>
        TicketItem.Create(line, Guid.NewGuid(), "Frieten", "Fries", 2);

    private static Ticket Create(params TicketItem[]? items)
    {
        var validItems = items is { Length: > 0 }
            ? items
            : [Item()];

        return Ticket.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            42,
            validItems,
            Created);
    }

    [Fact]
    public void Create_SetsAllInitialValues()
    {
        var order = Guid.NewGuid();
        var payment = Guid.NewGuid();
        var id = new TicketId(Guid.NewGuid());

        var ticket = Ticket.Create(order, payment, 12, [Item()], Created, id);

        Assert.Equal(id, ticket.Id);
        Assert.Equal(order, ticket.OrderId);
        Assert.Equal(payment, ticket.PaymentId);
        Assert.Equal(12, ticket.OrderNumber);
        Assert.Equal(TicketStatus.Waiting, ticket.Status);
        Assert.Equal(Created, ticket.CreatedAtUtc);
        Assert.Null(ticket.StartedAtUtc);
        Assert.Null(ticket.CompletedAtUtc);
        Assert.Equal(0, ticket.Version);
    }

    [Fact]
    public void Create_SortsItemsByLineNumber()
    {
        var ticket = Create(Item(3), Item(1), Item(2));

        Assert.Equal(new[] { 1, 2, 3 }, ticket.Items.Select(x => x.LineNumber));
    }

    [Fact]
    public void Create_GeneratesNonEmptyId()
    {
        Assert.NotEqual(Guid.Empty, Create().Id.Value);
    }

    [Fact]
    public void Create_RaisesTicketCreatedEvent()
    {
        var ticket = Create();

        var domainEvent = Assert.Single(ticket.DomainEvents.OfType<TicketCreated>());

        Assert.Equal(ticket.Id, domainEvent.TicketId);
        Assert.Equal(ticket.OrderId, domainEvent.OrderId);
    }

    [Fact]
    public void Create_RejectsNullItems()
    {
        Assert.Throws<ArgumentNullException>(() =>
            Ticket.Create(Guid.NewGuid(), Guid.NewGuid(), 1, null!, Created));
    }

    [Fact]
    public void Create_RejectsEmptyOrderId()
    {
        Assert.Throws<TicketDomainException>(() =>
            Ticket.Create(Guid.Empty, Guid.NewGuid(), 1, [Item()], Created));
    }

    [Fact]
    public void Create_RejectsEmptyPaymentId()
    {
        Assert.Throws<TicketDomainException>(() =>
            Ticket.Create(Guid.NewGuid(), Guid.Empty, 1, [Item()], Created));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Create_RejectsNonPositiveOrderNumber(int number)
    {
        Assert.Throws<TicketDomainException>(() =>
            Ticket.Create(Guid.NewGuid(), Guid.NewGuid(), number, [Item()], Created));
    }

    [Fact]
    public void Create_RejectsNoItems()
    {
        Assert.Throws<TicketDomainException>(() =>
            Ticket.Create(
                Guid.NewGuid(),
                Guid.NewGuid(),
                1,
                Array.Empty<TicketItem>(),
                Created));
    }

    [Fact]
    public void Create_RejectsDuplicateLineNumbers()
    {
        Assert.Throws<TicketDomainException>(() =>
            Create(Item(1), Item(1)));
    }

    [Theory]
    [InlineData(DateTimeKind.Local)]
    [InlineData(DateTimeKind.Unspecified)]
    public void Create_RejectsNonUtcCreatedTime(DateTimeKind kind)
    {
        var time = DateTime.SpecifyKind(Created, kind);

        Assert.Throws<TicketDomainException>(() =>
            Ticket.Create(Guid.NewGuid(), Guid.NewGuid(), 1, [Item()], time));
    }

    [Fact]
    public void Open_ChangesWaitingToPreparingAndIncrementsVersion()
    {
        var ticket = Create();
        var now = Created.AddMinutes(2);

        Assert.True(ticket.Open(now));

        Assert.Equal(TicketStatus.Preparing, ticket.Status);
        Assert.Equal(now, ticket.StartedAtUtc);
        Assert.Equal(1, ticket.Version);
    }

    [Fact]
    public void Open_RaisesStatusChangedEvent()
    {
        var ticket = Create();

        ticket.Open(Created.AddMinutes(1));

        var domainEvent = Assert.Single(
            ticket.DomainEvents.OfType<TicketStatusChanged>());

        Assert.Equal(ticket.Id, domainEvent.TicketId);
        Assert.Equal(ticket.OrderId, domainEvent.OrderId);
        Assert.Equal(TicketStatus.Preparing, domainEvent.Status);
        Assert.Equal(1, domainEvent.Version);
    }

    [Fact]
    public void Open_WhenAlreadyPreparing_IsNoOp()
    {
        var ticket = Create();

        ticket.Open(Created.AddMinutes(1));

        var started = ticket.StartedAtUtc;
        var version = ticket.Version;

        Assert.False(ticket.Open(Created.AddMinutes(2)));

        Assert.Equal(started, ticket.StartedAtUtc);
        Assert.Equal(version, ticket.Version);
    }

    [Fact]
    public void Open_WhenDone_Throws()
    {
        var ticket = Create();

        ticket.Open(Created.AddMinutes(1));
        ticket.Close(Created.AddMinutes(2));

        Assert.Throws<TicketDomainException>(() =>
            ticket.Open(Created.AddMinutes(3)));
    }

    [Theory]
    [InlineData(DateTimeKind.Local)]
    [InlineData(DateTimeKind.Unspecified)]
    public void Open_RejectsNonUtcTime(DateTimeKind kind)
    {
        var ticket = Create();

        Assert.Throws<TicketDomainException>(() =>
            ticket.Open(DateTime.SpecifyKind(Created, kind)));
    }

    [Fact]
    public void Close_WhenWaiting_Throws()
    {
        var ticket = Create();

        Assert.Throws<TicketDomainException>(() =>
            ticket.Close(Created.AddMinutes(1)));
    }

    [Fact]
    public void Close_WhenPreparing_MarksDoneAndIncrementsVersion()
    {
        var ticket = Create();

        ticket.Open(Created.AddMinutes(1));

        var completed = Created.AddMinutes(2);

        Assert.True(ticket.Close(completed));

        Assert.Equal(TicketStatus.Done, ticket.Status);
        Assert.Equal(completed, ticket.CompletedAtUtc);
        Assert.Equal(2, ticket.Version);
    }

    [Fact]
    public void Close_RaisesStatusChangedEvent()
    {
        var ticket = Create();

        ticket.Open(Created.AddMinutes(1));
        ticket.ClearDomainEvents();

        ticket.Close(Created.AddMinutes(2));

        var domainEvent = Assert.Single(
            ticket.DomainEvents.OfType<TicketStatusChanged>());

        Assert.Equal(TicketStatus.Done, domainEvent.Status);
        Assert.Equal(2, domainEvent.Version);
    }

    [Fact]
    public void Close_WhenAlreadyDone_IsNoOp()
    {
        var ticket = Create();

        ticket.Open(Created.AddMinutes(1));
        ticket.Close(Created.AddMinutes(2));

        var completed = ticket.CompletedAtUtc;

        Assert.False(ticket.Close(Created.AddMinutes(3)));

        Assert.Equal(completed, ticket.CompletedAtUtc);
        Assert.Equal(2, ticket.Version);
    }

    [Theory]
    [InlineData(DateTimeKind.Local)]
    [InlineData(DateTimeKind.Unspecified)]
    public void Close_RejectsNonUtcTime(DateTimeKind kind)
    {
        var ticket = Create();

        ticket.Open(Created.AddMinutes(1));

        Assert.Throws<TicketDomainException>(() =>
            ticket.Close(DateTime.SpecifyKind(Created, kind)));
    }

    [Fact]
    public void ClearDomainEvents_RemovesRaisedEvents()
    {
        var ticket = Create();

        Assert.NotEmpty(ticket.DomainEvents);

        ticket.ClearDomainEvents();

        Assert.Empty(ticket.DomainEvents);
    }
}