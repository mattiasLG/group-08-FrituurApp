using FrituurApp.Shared.Domain.DomainEvents;

namespace FrituurApp.Backend.Tests.TestDoubles;

internal sealed record TestEvent : IDomainEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
