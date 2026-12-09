namespace FrituurApp.Payments.Domain.Events;

public interface IDomainEvent
{
    DateTime OccurredOnUtc { get; }
}
