namespace FrituurApp.Shared.Domain.DomainEvents;

/// <summary>
/// Base class for domain events. Every bounded context derives a small
/// <c>&lt;Aggregate&gt;DomainEvent</c> class from this, so the FQDN is always
/// <c>FrituurApp.&lt;BoundedContext&gt;.&lt;Aggregate&gt;.&lt;Event&gt;</c>.
/// </summary>
public abstract class BaseDomainEvent(
    string eventName,
    string aggregateName,
    string boundedContext,
    string companyName = nameof(FrituurApp)
) : IDomainEvent
{
    public Guid EventId { get; private init; } = Guid.NewGuid();
    public string FQDN { get; private init; } = $"{companyName}.{boundedContext}.{aggregateName}.{eventName}";
    public DateTime OccurredOn { get; private init; } = DateTime.UtcNow;
}
