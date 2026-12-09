using FrituurApp.Shared.Domain.DomainEvents;

namespace FrituurApp.Shared.Domain;
// For aggregates that own their identity (currently Order and Ticket).
public abstract class AggregateRoot : IAggregateRoot
{
    private readonly DomainEventCollection _domainEvents = new();
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.Events;

    protected void Raise(IDomainEvent domainEvent) => _domainEvents.Add(domainEvent);
    public void ClearDomainEvents() => _domainEvents.Clear();
}

// For aggregates using Entity<TId> and a strongly typed identity (currently Item).
public abstract class AggregateRoot<TId> : Entity<TId>, IAggregateRoot
    where TId : struct, IEntityId
{
    private readonly DomainEventCollection _domainEvents = new();
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.Events;
    protected AggregateRoot(TId id) : base(id) {}
    protected AggregateRoot() { }
    protected void RaiseDomainEvent(IDomainEvent domainEvent)
    {
        _domainEvents.Add(domainEvent);
    }
    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }
}
