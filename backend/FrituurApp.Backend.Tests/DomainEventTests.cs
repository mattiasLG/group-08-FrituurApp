using FrituurApp.Backend.Tests.TestDoubles;
using FrituurApp.Shared.Domain;
using FrituurApp.Shared.Domain.DomainEvents;
using FrituurApp.Tickets.Domain.Tickets;
using FrituurApp.Tickets.Domain.Tickets.Events;

namespace FrituurApp.Backend.Tests;

public sealed class DomainEventTests
{
    [Fact]
    public void TicketUsesSharedEventsAndPreservesStatusTransitions()
    {
        DateTime now = DateTime.UtcNow;
        Ticket ticket = TestTickets.Create(now);
        IAggregateRoot aggregate = ticket;
        Assert.IsType<TicketCreated>(Assert.Single(aggregate.DomainEvents));

        Assert.True(ticket.Open(now.AddSeconds(1)));
        Assert.False(ticket.Open(now.AddSeconds(2)));
        Assert.True(ticket.Close(now.AddSeconds(3)));
        Assert.False(ticket.Close(now.AddSeconds(4)));

        Assert.Equal(TicketStatus.Done, ticket.Status);
        Assert.Equal(2, ticket.Version);
        Assert.Equal(3, aggregate.DomainEvents.Count);

        TicketStatusChanged[] changes = aggregate.DomainEvents.OfType<TicketStatusChanged>().ToArray();
        Assert.Equal(new[] { TicketStatus.Preparing, TicketStatus.Done }, changes.Select(change => change.Status));
        Assert.All(changes, change => Assert.Equal("FrituurApp.Tickets.Ticket.TicketStatusChanged", change.FQDN));
        Assert.Equal(2, changes.Select(change => change.EventId).Distinct().Count());
    }

    [Fact]
    public void EventsCannotBeMutatedOutsideAggregateAndTheReadOnlyViewStaysCurrent()
    {
        Ticket ticket = TestTickets.Create(DateTime.UtcNow);
        IReadOnlyCollection<IDomainEvent> view = ticket.DomainEvents;
        ICollection<IDomainEvent> mutableView = Assert.IsAssignableFrom<ICollection<IDomainEvent>>(view);
        Assert.Throws<NotSupportedException>(() => mutableView.Clear());

        ticket.ClearDomainEvents();
        Assert.Empty(view);
        ticket.Open(DateTime.UtcNow);
        Assert.Single(view);
    }

    [Fact]
    public void TypedAggregateUsesSameEventStorageAndKeepsItsIdentity()
    {
        TestId id = new(Guid.NewGuid());
        TypedAggregate aggregate = new(id);
        aggregate.Change();
        Assert.Equal(id, aggregate.Id);
        Assert.IsType<TestEvent>(Assert.Single(((IAggregateRoot)aggregate).DomainEvents));
        aggregate.ClearDomainEvents();
        Assert.Empty(aggregate.DomainEvents);
    }
}
