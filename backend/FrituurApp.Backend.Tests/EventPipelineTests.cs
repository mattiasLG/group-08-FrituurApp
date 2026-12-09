using FrituurApp.Backend.Tests.TestDoubles;
using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Shared.Infrastructure.Messaging.DomainEvents;
using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Interceptors;
using FrituurApp.Tickets.Application.Contracts.Ports;
using FrituurApp.Tickets.Application.Tickets;
using FrituurApp.Tickets.Domain.Tickets;
using FrituurApp.Tickets.Domain.Tickets.Events;
using FrituurApp.Tickets.Infrastructure.Persistence.EntityFramework;
using FrituurApp.Tickets.Infrastructure.Persistence.EntityFramework.Configuration;
using FrituurApp.Tickets.Infrastructure.Persistence.EntityFramework.Repositories;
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
        RecordingTicketStatusPublisher publisher = new(steps);
        using ServiceProvider provider = Services(publisher).BuildServiceProvider();
        using IServiceScope scope = provider.CreateScope();
        await using TicketsDbContext context = new(Options(Interceptor(scope), new StepRecordingCommitSpy(steps)));
        TicketsUnitOfWork uow = new(context, new TicketRepository(context));
        Ticket ticket = TestTickets.Create(DateTime.UtcNow);

        await uow.Save<ITicketRepository>(ticket);
        await uow.Do();
        ticket.Open(DateTime.UtcNow);
        await uow.Do();
        await uow.Do(); // Nothing new to publish.
        ticket.Close(DateTime.UtcNow);
        await uow.Do();

        Assert.Equal(new[] { "commit", "commit", "publish:Preparing", "commit", "commit", "publish:Done" }, steps);
        Assert.Equal(new[] { 1, 2 }, publisher.Messages.Select(message => message.Version));
        Assert.Empty(ticket.DomainEvents);
    }

    [Fact]
    public async Task FailedDatabaseSaveDoesNotPublishOrDiscardDomainEvents()
    {
        List<string> steps = [];
        RecordingTicketStatusPublisher publisher = new(steps);
        using ServiceProvider provider = Services(publisher).BuildServiceProvider();
        using IServiceScope scope = provider.CreateScope();
        await using TicketsDbContext context = new(Options(Interceptor(scope), new StepRecordingCommitSpy(steps, fail: true)));
        Ticket ticket = TestTickets.Create(DateTime.UtcNow);
        ticket.Open(DateTime.UtcNow);
        context.Tickets.Add(ticket);

        await Assert.ThrowsAsync<InvalidOperationException>(() => context.SaveChangesAsync());

        Assert.Empty(publisher.Messages);
        Assert.NotEmpty(ticket.DomainEvents);
    }

    [Fact]
    public async Task PolicyFailurePropagatesAndRetriedEventKeepsItsId()
    {
        List<string> steps = [];
        RecordingTicketStatusPublisher publisher = new(steps) { Fail = true };
        using ServiceProvider provider = Services(publisher).BuildServiceProvider();
        using IServiceScope scope = provider.CreateScope();
        await using TicketsDbContext context = new(Options(Interceptor(scope), new StepRecordingCommitSpy(steps)));
        Ticket ticket = TestTickets.Create(DateTime.UtcNow);
        ticket.Open(DateTime.UtcNow);
        context.Tickets.Add(ticket);

        await Assert.ThrowsAsync<InvalidOperationException>(() => context.SaveChangesAsync());
        Assert.NotEmpty(ticket.DomainEvents);

        publisher.Fail = false;
        await context.SaveChangesAsync();

        Assert.Equal(publisher.Messages[0].EventId, publisher.Messages[1].EventId);
        Assert.Empty(ticket.DomainEvents);
    }

    private static ServiceCollection Services(RecordingTicketStatusPublisher publisher)
    {
        ServiceCollection services = new();
        services.AddLogging();
        services.AddDomainEventServices();
        services.AddSingleton<ITicketStatusPublisher>(publisher);
        services.AddScoped<IPolicy<TicketStatusChanged>, WhenTicketStatusChangedPublishIntegrationEvent>();
        return services;
    }

    private static PublishDomainEventsInterceptor Interceptor(IServiceScope scope) =>
        scope.ServiceProvider.GetRequiredService<PublishDomainEventsInterceptor>();

    private static DbContextOptions<TicketsDbContext> Options(params IInterceptor[] interceptors) =>
        new DbContextOptionsBuilder<TicketsDbContext>()
            .UseNpgsql(TestConfiguration.ConnectionString)
            .AddInterceptors(interceptors)
            .Options;
}
