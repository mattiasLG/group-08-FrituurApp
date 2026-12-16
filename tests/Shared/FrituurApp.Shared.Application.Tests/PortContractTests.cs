using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Shared.Domain;
using FrituurApp.Shared.Domain.DomainEvents;

namespace FrituurApp.Shared.Application.Tests;

public sealed class PortContractTests
{
    [Fact] public async Task IUseCase_WithOutput_ExposesInputAndReturnsOutput()
    {
        IUseCase<int, string> useCase = new EchoUseCase();
        Assert.Equal("value:7", await useCase.Execute(7));
    }
    [Fact] public async Task IUseCase_WithoutOutput_ExecutesInput()
    {
        var useCase = new RecordingUseCase();
        await useCase.Execute("hello");
        Assert.Equal("hello", useCase.Received);
    }
    [Fact] public async Task IPolicy_ReceivesDomainEvent()
    {
        var policy = new RecordingPolicy();
        var domainEvent = new SampleEvent();
        await policy.Execute(domainEvent);
        Assert.Same(domainEvent, policy.Received);
    }
    [Fact] public void IAuthorizationService_ContractCanBeImplemented()
    {
        IAuthorizationService service = new RecordingAuthorizationService();
        service.Authorize("Staff", "ManageMenu");
    }
    [Fact] public async Task IUnitOfWork_ContractCanBeImplemented()
    {
        IUnitOfWork unitOfWork = new RecordingUnitOfWork();
        await unitOfWork.Do();
        var aggregate = new SampleAggregate();
        await unitOfWork.Save<SampleRepository>(aggregate);
        Assert.IsType<SampleRepository>(unitOfWork.Repo<SampleRepository>());
    }

    private sealed class EchoUseCase : IUseCase<int, string> { public Task<string> Execute(int input) => Task.FromResult($"value:{input}"); }
    private sealed class RecordingUseCase : IUseCase<string> { public string? Received { get; private set; } public Task Execute(string input) { Received = input; return Task.CompletedTask; } }
    private sealed record SampleEvent : IDomainEvent { public string FQDN => "test.event"; public DateTime OccurredOn => DateTime.UtcNow; }
    private sealed class RecordingPolicy : IPolicy<SampleEvent> { public SampleEvent? Received { get; private set; } public Task Execute(SampleEvent domainEvent) { Received = domainEvent; return Task.CompletedTask; } }
    private sealed class RecordingAuthorizationService : IAuthorizationService { public void Authorize(string userRole, string permission) { Assert.Equal("Staff", userRole); Assert.Equal("ManageMenu", permission); } }
    private sealed class SampleId(Guid value) : IEntityId { public Guid Value { get; } = value; }
    private sealed class SampleAggregate : IAggregateRoot { public IReadOnlyCollection<IDomainEvent> DomainEvents => []; public void ClearDomainEvents() { } }
    private sealed class SampleRepository : IRepository { }
    private sealed class RecordingUnitOfWork : IUnitOfWork
    {
        private readonly SampleRepository _repository = new();
        public Task Do() => Task.CompletedTask;
        public Task Save<TRepository>(IAggregateRoot aggregateRoot) where TRepository : IRepository { Assert.IsType<SampleAggregate>(aggregateRoot); return Task.CompletedTask; }
        public TRepository Repo<TRepository>() where TRepository : IRepository => (TRepository)(object)_repository;
    }
}
