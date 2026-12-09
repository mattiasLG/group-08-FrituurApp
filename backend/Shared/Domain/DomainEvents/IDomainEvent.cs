namespace FrituurApp.Shared.Domain.DomainEvents;

public interface IDomainEvent
{
    string FQDN => GetType().FullName ?? GetType().Name;
    DateTime OccurredOn { get; }
}
