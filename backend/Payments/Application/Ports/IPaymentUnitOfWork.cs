using FrituurApp.Shared.Application.Contracts.Ports;

namespace FrituurApp.Payments.Application.Ports;

public interface IPaymentUnitOfWork : IUnitOfWork
{
    Task DoAsync(CancellationToken cancellationToken = default);
}
