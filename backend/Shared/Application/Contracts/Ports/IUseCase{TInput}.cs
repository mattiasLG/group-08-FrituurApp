namespace FrituurApp.Shared.Application.Contracts.Ports;

public interface IUseCase<in TInput>
{
    Task Execute(TInput input, CancellationToken cancellationToken = default);
}
