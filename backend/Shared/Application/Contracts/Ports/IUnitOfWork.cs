using FrituurApp.Shared.Domain;

namespace FrituurApp.Shared.Application.Contracts.Ports;

public interface IUnitOfWork
{
    Task Do();
    Task Save<TRepository>(IAggregateRoot aggregateRoot) where TRepository : IRepository;
    TRepository Repo<TRepository>() where TRepository : IRepository;
}
