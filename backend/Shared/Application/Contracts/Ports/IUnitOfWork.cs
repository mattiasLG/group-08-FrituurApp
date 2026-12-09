namespace FrituurApp.Shared.Application.Contracts.Ports;

public interface IUnitOfWork
{
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
