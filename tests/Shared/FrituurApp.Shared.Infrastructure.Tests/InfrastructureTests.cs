using System.Text.Json;
using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Shared.Domain;
using FrituurApp.Shared.Domain.DomainEvents;
using FrituurApp.Shared.Infrastructure.Messaging.DomainEvents;
using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework;
using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Configuration.Converters;
using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Interceptors;
using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Repositories;
using FrituurApp.Shared.Infrastructure.WebApi;
using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Configuration;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;


namespace FrituurApp.Shared.Infrastructure.Tests;

public sealed class InfrastructureTests
{
    [Fact]
    public async Task DomainEventPublisher_PublishesToEveryRegisteredListener()
    {
        var publisher = new TestDomainEventPublisher();
        var first = new RecordingListener();
        var second = new RecordingListener();

        publisher.Register(first);
        publisher.Register(second);

        var domainEvent = new SampleEvent();

        await publisher.Publish(domainEvent);

        Assert.Same(domainEvent, first.Received);
        Assert.Same(domainEvent, second.Received);
    }

    [Fact]
    public async Task DomainEventPublisher_WithNoListeners_Completes()
    {
        var publisher = new TestDomainEventPublisher();

        await publisher.Publish(new SampleEvent());
    }

    [Fact]
    public async Task DomainEventPublisher_PropagatesListenerFailure()
    {
        var publisher = new TestDomainEventPublisher();
        publisher.Register(new ThrowingListener());

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => publisher.Publish(new SampleEvent()));
    }

    [Fact]
    public void DomainDbContext_QueuesAndClearsEvents()
    {
        using var context = new TestDomainDbContext(Guid.NewGuid().ToString());

        var first = new SampleEvent();
        var second = new SampleEvent();

        context.QueueDomainEvent([first, second]);

        Assert.Equal(2, context.GetQueuedDomainEvents().Count);
        Assert.Same(first, context.GetQueuedDomainEvents().First());

        context.ClearQueuedDomainEvents();

        Assert.Empty(context.GetQueuedDomainEvents());
    }

    [Fact]
    public void QueryDbContext_DefaultsToNoTracking()
    {
        using var context = new TestQueryDbContext(Guid.NewGuid().ToString());

        Assert.Equal(
            QueryTrackingBehavior.NoTracking,
            context.ChangeTracker.QueryTrackingBehavior);
    }

    [Fact]
    public async Task PublishDomainEventsInterceptor_ClearsAggregateEventsAndQueueAfterSave()
    {
        var publisher = new TestDomainEventPublisher();

        var interceptor = new PublishDomainEventsInterceptor(
            publisher,
            NullLogger<PublishDomainEventsInterceptor>.Instance);

        await using var context = new TestDomainDbContext(
            Guid.NewGuid().ToString(),
            interceptor);

        var aggregate = new TestAggregate(EntityId.New<TestId>());
        aggregate.Raise();

        context.Aggregates.Add(aggregate);

        await context.SaveChangesAsync();

        Assert.Empty(aggregate.DomainEvents);
        Assert.Empty(context.GetQueuedDomainEvents());
    }

    [Fact]
    public void EntityIdConverter_ConvertsToAndFromGuid()
    {
        var converter = new EntityIdConverter<TestId>();
        var id = new TestId(Guid.NewGuid());

        Assert.Equal(id.Value, converter.ConvertToProvider(id));
        Assert.Equal(id, converter.ConvertFromProvider(id.Value));
    }

    [Fact]
    public void SinglePropertyValueObjectConverter_ConvertsPrice()
    {
        var converter = new SinglePropertyValueObjectConverter<TestAmount, decimal>();
        var value = new TestAmount(12.34m);

        Assert.Equal(12.34m, converter.ConvertToProvider(value));
        Assert.Equal(value, converter.ConvertFromProvider(12.34m));
    }

    [Fact]
    public async Task GenericRepository_SavesFindsChecksAndRemovesAggregate()
    {
        var options = Guid.NewGuid().ToString();

        await using var context = new TestDomainDbContext(options);

        var repository = new TestRepository(context);
        var aggregate = new TestAggregate(EntityId.New<TestId>());

        Assert.False(await repository.Exists(aggregate.Id));

        await repository.Save(aggregate);
        await context.SaveChangesAsync();

        Assert.True(await repository.Exists(aggregate.Id));

        var loaded = await repository.ById(aggregate.Id);

        Assert.True(loaded.HasValue);

        await repository.Remove(aggregate);
        await context.SaveChangesAsync();

        Assert.False(await repository.Exists(aggregate.Id));
    }

    [Fact]
    public async Task GenericRepository_Save_DoesNotReAddTrackedAggregate()
    {
        var options = Guid.NewGuid().ToString();

        await using var context = new TestDomainDbContext(options);

        var aggregate = new TestAggregate(EntityId.New<TestId>());

        context.Aggregates.Add(aggregate);

        var repository = new TestRepository(context);

        await repository.Save(aggregate);

        Assert.Single(context.ChangeTracker.Entries<TestAggregate>());
    }

    [Fact]
    public async Task UnitOfWork_RegistersResolvesAndSavesThroughRepository()
    {
        var options = Guid.NewGuid().ToString();

        await using var context = new TestDomainDbContext(options);

        var unit = new TestUnitOfWork(context);
        var repository = new TestRepository(context);

        unit.RegisterRepository<ITestRepository>(repository);

        Assert.Same(repository, unit.Repo<ITestRepository>());

        var aggregate = new TestAggregate(EntityId.New<TestId>());

        await unit.Save<ITestRepository>(aggregate);
        await unit.Do();

        Assert.True(await repository.Exists(aggregate.Id));
    }

    [Fact]
    public void UnitOfWork_ThrowsForUnregisteredRepository()
    {
        var options = Guid.NewGuid().ToString();

        using var context = new TestDomainDbContext(options);

        var unit = new TestUnitOfWork(context);

        Assert.Throws<InvalidOperationException>(
            () => unit.Repo<ITestRepository>());
    }

    [Fact]
    public async Task ExceptionHandler_MapsDomainExceptionTo400ProblemDetails()
        => await AssertProblem(
            new DomainException("domain issue"),
            400,
            "Bad Request");

    [Fact]
    public async Task ExceptionHandler_MapsArgumentExceptionTo422ProblemDetails()
        => await AssertProblem(
            new ArgumentException("invalid input"),
            422,
            "Validation Error");

    [Fact]
    public async Task ExceptionHandler_MapsNotFoundTo404ProblemDetails()
        => await AssertProblem(
            new FrituurApp.Shared.Exceptions.NotFoundException("missing"),
            404,
            "Not Found");

    [Fact]
    public async Task ExceptionHandler_MapsUnauthorizedTo401ProblemDetails()
        => await AssertProblem(
            new UnauthorizedAccessException("denied"),
            401,
            "Unauthorized");

    [Fact]
    public async Task ExceptionHandler_MapsInvalidOperationTo409ProblemDetails()
        => await AssertProblem(
            new InvalidOperationException("conflict"),
            409,
            "Conflict");

    [Fact]
    public async Task ExceptionHandler_MapsUnexpectedExceptionTo500ProblemDetails()
        => await AssertProblem(
            new Exception("unexpected"),
            500,
            "An error occurred");

    private static async Task AssertProblem(
        Exception exception,
        int status,
        string title)
    {
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();

        var handler = new GlobalExceptionHandler(
            NullLogger<GlobalExceptionHandler>.Instance);

        Assert.True(await handler.TryHandleAsync(
            context,
            exception,
            CancellationToken.None));

        Assert.Equal(status, context.Response.StatusCode);

        context.Response.Body.Position = 0;

        using var document = await JsonDocument.ParseAsync(context.Response.Body);

        Assert.Equal(
            status,
            document.RootElement.GetProperty("status").GetInt32());

        Assert.Equal(
            title,
            document.RootElement.GetProperty("title").GetString());

        Assert.Equal(
            exception.Message,
            document.RootElement.GetProperty("detail").GetString());
    }

    private sealed class TestDomainEventPublisher()
        : GenericDomainEventPublisher(
            new List<IDomainEventListener>(),
            NullLogger<GenericDomainEventPublisher>.Instance);

    private sealed record SampleEvent : IDomainEvent
    {
        public string FQDN => "test.event";
        public DateTime OccurredOn => DateTime.UtcNow;
    }

    private sealed class RecordingListener : IDomainEventListener
    {
        public IDomainEvent? Received { get; private set; }

        public Task Listen(IDomainEvent domainEvent)
        {
            Received = domainEvent;
            return Task.CompletedTask;
        }
    }

    private sealed class ThrowingListener : IDomainEventListener
    {
        public Task Listen(IDomainEvent domainEvent)
        {
            return Task.FromException(
                new InvalidOperationException("listener failed"));
        }
    }

    public readonly record struct TestId(Guid Value) : IEntityId;

    public sealed record TestAmount(decimal Value) : ValueObject;

    public sealed class TestAggregate(TestId id)
        : AggregateRoot<TestId>(id)
    {
        public void Raise() => RaiseDomainEvent(new SampleEvent());

        public override void ValidateState()
        {
        }
    }

    public sealed class TestDomainDbContext(
        string databaseName,
        PublishDomainEventsInterceptor? interceptor = null)
        : DomainDbContext
    {
        public DbSet<TestAggregate> Aggregates => Set<TestAggregate>();

        protected override void OnConfiguring(
            DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseInMemoryDatabase(databaseName);

            if (interceptor is not null)
            {
                optionsBuilder.AddInterceptors(interceptor);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TestAggregate>().HasKey(x => x.Id);

            modelBuilder.Entity<TestAggregate>()
                .Property(x => x.Id)
                .HasConversion(
                    id => id.Value,
                    value => new TestId(value));

            base.OnModelCreating(modelBuilder);
        }
    }

    public sealed class TestQueryDbContext(string databaseName)
        : QueryDbContext
    {
        protected override void OnConfiguring(
            DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseInMemoryDatabase(databaseName);
        }
    }

    private interface ITestRepository
        : IRepository<TestAggregate, TestId>;

    private sealed class TestRepository(TestDomainDbContext context)
        : EfCoreGenericRepository<TestAggregate, TestId, TestDomainDbContext>(context),
          ITestRepository;

    private sealed class TestUnitOfWork(TestDomainDbContext context)
        : BaseEntityFrameworkUoW<TestDomainDbContext>(
            context,
            NullLogger.Instance);
}