namespace FrituurApp.Shared.Domain.DomainEvents;

internal sealed class DomainEventCollection
{
    private readonly List<IDomainEvent> _events = [];
    public IReadOnlyCollection<IDomainEvent> Events { get; }

    public DomainEventCollection() => Events = _events.AsReadOnly();

    public void Add(IDomainEvent domainEvent)
    {
        ArgumentNullException.ThrowIfNull(domainEvent);
        _events.Add(domainEvent);
    }

    public void Clear() => _events.Clear();
}
