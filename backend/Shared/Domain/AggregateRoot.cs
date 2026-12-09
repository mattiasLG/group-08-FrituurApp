using FrituurApp.Shared.Domain.DomainEvents;

namespace FrituurApp.Shared.Domain;

public abstract class AggregateRoot<TId> : Entity<TId>, IAggregateRoot
    where TId : struct, IEntityId
{
    private readonly DomainEventCollection _domainEvents = new();
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.Events;
    protected AggregateRoot(TId id) : base(id) { }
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
