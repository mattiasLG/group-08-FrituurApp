using FrituurApp.Shared.Domain;
namespace FrituurApp.Shared.Application.Contracts.Ports;

public interface IUnitOfWork
{
    TRepository Repo<TRepository>() where TRepository : class, IRepository;
    Task Save<TRepository>(IAggregateRoot aggregate, CancellationToken cancellationToken = default)
        where TRepository : class, IRepository;
    Task Do(CancellationToken cancellationToken = default);
}
