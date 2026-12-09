namespace FrituurApp.Shared.Domain;

public interface IRepository
{
    Task Save(IAggregateRoot aggregate, CancellationToken cancellationToken = default);
}
