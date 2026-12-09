namespace FrituurApp.Tickets.Domain.Events;

public interface IDomainEvent
{
    DateTime OccurredOnUtc { get; }
}