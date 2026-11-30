namespace FrituurApp.Orders.Domain.Events;

public interface IDomainEvent
{
    DateTime OccurredOnUtc { get; }
}