namespace FrituurApp.Shared.Application.Contracts.Ports;

public interface IUseCase<in TInput, TOutput>
{
    Task<TOutput> Execute(TInput input, CancellationToken cancellationToken = default);
}
