using FrituurApp.Shared.Domain;
using FrituurApp.Shared.Domain.DomainEvents;
using FrituurApp.Tickets.Domain.Entities;
using FrituurApp.Tickets.Domain.Enums;
using FrituurApp.Tickets.Domain.Events;
using FrituurApp.Tickets.Domain.ValueObjects;

namespace FrituurApp.Backend.Tests;

public sealed class DomainEventTests
{
    [Fact]
    public void TicketUsesSharedEventsAndPreservesStatusTransitions()
    {
        var now = DateTime.UtcNow;
        var ticket = CreateTicket(now);
        IAggregateRoot aggregate = ticket;
        Assert.IsType<TicketCreatedEvent>(Assert.Single(aggregate.DomainEvents));

        Assert.True(ticket.Open(now.AddSeconds(1)));
        Assert.False(ticket.Open(now.AddSeconds(2)));
        Assert.True(ticket.Close(now.AddSeconds(3)));
        Assert.False(ticket.Close(now.AddSeconds(4)));

        Assert.Equal(TicketStatus.Done, ticket.Status);
        Assert.Equal(2, ticket.Version);
        Assert.Equal(3, aggregate.DomainEvents.Count);
        var changes = aggregate.DomainEvents.OfType<TicketStatusChangedEvent>().ToArray();
        Assert.Equal(new[] { TicketStatus.Preparing, TicketStatus.Done }, changes.Select(change => change.Status));
        Assert.All(changes, change => Assert.Equal(change.OccurredOnUtc, ((IDomainEvent)change).OccurredOn));
    }

    [Fact]
    public void EventsCannotBeMutatedOutsideAggregateAndTheReadOnlyViewStaysCurrent()
    {
        var ticket = CreateTicket(DateTime.UtcNow);
        var view = ticket.DomainEvents;
        var mutableView = Assert.IsAssignableFrom<ICollection<IDomainEvent>>(view);
        Assert.Throws<NotSupportedException>(() => mutableView.Clear());

        ticket.ClearDomainEvents();
        Assert.Empty(view);
        ticket.Open(DateTime.UtcNow);
        Assert.Single(view);
    }

    [Fact]
    public void TypedAggregateUsesSameEventStorageAndKeepsItsIdentity()
    {
        var id = new TestId(Guid.NewGuid());
        var aggregate = new TypedAggregate(id);
        aggregate.Change();
        Assert.Equal(id, aggregate.Id);
        Assert.IsType<TestEvent>(Assert.Single(((IAggregateRoot)aggregate).DomainEvents));
        aggregate.ClearDomainEvents();
        Assert.Empty(aggregate.DomainEvents);
    }

    internal static Ticket CreateTicket(DateTime now) => Ticket.Create(
        Guid.NewGuid(), Guid.NewGuid(), 123,
        [TicketItem.Create(1, Guid.NewGuid(), "Frieten", "Fries", 2)], now);

    private readonly record struct TestId(Guid Value) : IEntityId;
    private sealed record TestEvent : IDomainEvent
    {
        public DateTime OccurredOn { get; } = DateTime.UtcNow;
    }
    private sealed class TypedAggregate(TestId id) : AggregateRoot<TestId>(id)
    {
        public void Change() => RaiseDomainEvent(new TestEvent());
        public override void ValidateState() { }
    }
}
