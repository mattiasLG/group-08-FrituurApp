namespace FrituurApp.Shared.Domain.DomainEvents;

public interface IDomainEvent
{
    string FQDN { get; }
    DateTime OccurredOn { get; }
}
