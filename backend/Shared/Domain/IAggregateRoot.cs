using FrituurApp.Shared.Domain.DomainEvents;

namespace FrituurApp.Shared.Domain;

public interface IAggregateRoot
{
    IReadOnlyCollection<IDomainEvent> DomainEvents { get; }
    void ClearDomainEvents();
}
