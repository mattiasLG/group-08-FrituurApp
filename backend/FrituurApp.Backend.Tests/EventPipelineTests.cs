using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Shared.Infrastructure.Messaging.DomainEvents;
using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Interceptors;
using FrituurApp.Tickets.Application.Common;
using FrituurApp.Tickets.Application.Ports;
using FrituurApp.Tickets.Domain.Events;
using FrituurApp.Tickets.Domain.Repositories;
using FrituurApp.Tickets.Infrastructure.Persistence;
using FrituurApp.Tickets.Infrastructure.Persistence.Repositories;
using FrituurApp.Tickets.Shared.IntegrationEvents;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;

namespace FrituurApp.Backend.Tests;

public sealed class EventPipelineTests
{
    [Fact]
    public async Task RealInterceptorAwaitsPolicyAfterCommitAndDoesNotPublishTheSameTransitionTwice()
    {
        List<string> steps = [];
        var sender = new RecordingPublisher(steps);
        using var provider = Services(sender).BuildServiceProvider();
        using var scope = provider.CreateScope();
        var options = Options(scope.ServiceProvider.GetRequiredService<PublishDomainEventsInterceptor>(), new CommitSpy(steps));
        await using var context = new TicketsDbContext(options);
        var uow = new TicketsUnitOfWork(context, new TicketRepository(context));
        var ticket = DomainEventTests.CreateTicket(DateTime.UtcNow);
        await uow.Save<ITicketRepository>(ticket);
        await uow.Do();
        ticket.Open(DateTime.UtcNow);
        await uow.Do();
        await uow.Do(); // Nothing new to publish.
        ticket.Close(DateTime.UtcNow);
        await uow.Do();
        Assert.Equal(new[] { "commit", "commit", "publish:Preparing", "commit", "commit", "publish:Done" }, steps);
        Assert.Equal(new[] { 1, 2 }, sender.Messages.Select(message => message.Version));
        Assert.Empty(ticket.DomainEvents);
    }

    [Fact]
    public async Task FailedDatabaseSaveDoesNotPublishOrDiscardDomainEvents()
    {
        List<string> steps = [];
        var sender = new RecordingPublisher(steps);
        using var provider = Services(sender).BuildServiceProvider();
        using var scope = provider.CreateScope();
        await using var context = new TicketsDbContext(Options(
            scope.ServiceProvider.GetRequiredService<PublishDomainEventsInterceptor>(), new CommitSpy(steps, fail: true)));
        var ticket = DomainEventTests.CreateTicket(DateTime.UtcNow);
        ticket.Open(DateTime.UtcNow);
        context.Tickets.Add(ticket);
        await Assert.ThrowsAsync<InvalidOperationException>(() => context.SaveChangesAsync());
        Assert.Empty(sender.Messages);
        Assert.NotEmpty(ticket.DomainEvents);
    }

    [Fact]
    public async Task PolicyFailurePropagatesAndRetriedEventKeepsItsId()
    {
        List<string> steps = [];
        var sender = new RecordingPublisher(steps) { Fail = true };
        using var provider = Services(sender).BuildServiceProvider();
        using var scope = provider.CreateScope();
        await using var context = new TicketsDbContext(Options(
            scope.ServiceProvider.GetRequiredService<PublishDomainEventsInterceptor>(), new CommitSpy(steps)));
        var ticket = DomainEventTests.CreateTicket(DateTime.UtcNow);
        ticket.Open(DateTime.UtcNow);
        context.Tickets.Add(ticket);
        await Assert.ThrowsAsync<InvalidOperationException>(() => context.SaveChangesAsync());
        Assert.NotEmpty(ticket.DomainEvents);
        sender.Fail = false;
        await context.SaveChangesAsync();
        Assert.Equal(sender.Messages[0].EventId, sender.Messages[1].EventId);
        Assert.Empty(ticket.DomainEvents);
    }

    private static ServiceCollection Services(RecordingPublisher sender)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddDomainEventServices();
        services.AddSingleton<ITicketStatusPublisher>(sender);
        services.AddScoped<IPolicy<TicketStatusChangedEvent>, PublishTicketStatusChanges>();
        return services;
    }
    private static DbContextOptions<TicketsDbContext> Options(params IInterceptor[] interceptors) =>
        new DbContextOptionsBuilder<TicketsDbContext>()
            .UseNpgsql("Host=localhost;Database=unused;Username=unused;Password=unused")
            .AddInterceptors(interceptors).Options;

    private sealed class CommitSpy(List<string> steps, bool fail = false) : SaveChangesInterceptor
    {
        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData,
            InterceptionResult<int> result, CancellationToken cancellationToken = default)
        {
            if (fail) throw new InvalidOperationException("Database failure.");
            steps.Add("commit");
            return ValueTask.FromResult(InterceptionResult<int>.SuppressWithResult(1));
        }
    }
    private sealed class RecordingPublisher(List<string> steps) : ITicketStatusPublisher
    {
        public List<TicketStatusChangedIntegrationEvent> Messages { get; } = [];
        public bool Fail { get; set; }
        public async Task PublishAsync(TicketStatusChangedIntegrationEvent message, CancellationToken cancellationToken = default)
        {
            await Task.Yield(); // The entire policy must be awaited by SaveChangesAsync.
            Messages.Add(message);
            if (Fail) throw new InvalidOperationException("Publisher failure.");
            steps.Add("publish:" + message.Status);
        }
    }
}
