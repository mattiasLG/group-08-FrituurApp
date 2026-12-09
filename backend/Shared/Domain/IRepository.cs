using Aornis;
namespace FrituurApp.Shared.Domain;

public interface IRepository
{
    Task Save(IAggregateRoot aggregate, CancellationToken cancellationToken = default);
}

public interface IRepository<TAggregate, TId> : IRepository
    where TAggregate : AggregateRoot<TId>
    where TId : struct, IEntityId
{
    Task<bool> Exists(TId id, CancellationToken cancellationToken = default);
    Task<Optional<TAggregate>> ById(TId id, CancellationToken cancellationToken = default);
    Task Save(TAggregate aggregate, CancellationToken cancellationToken = default);
    Task Remove(TAggregate aggregate, CancellationToken cancellationToken = default);

    Task IRepository.Save(IAggregateRoot aggregate, CancellationToken cancellationToken) =>
        aggregate is TAggregate typed
            ? Save(typed, cancellationToken)
            : throw new ArgumentException($"Expected {typeof(TAggregate).Name}.", nameof(aggregate));
}
