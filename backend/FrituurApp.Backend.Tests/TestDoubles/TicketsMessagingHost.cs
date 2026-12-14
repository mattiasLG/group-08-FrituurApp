using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Tickets.Application.Contracts.Data;
using FrituurApp.Tickets.Application.Tickets;
using FrituurApp.Tickets.Domain.Tickets.Events;
using FrituurApp.Tickets.Main.Modules.Messaging.IntegrationEvents;
using FrituurApp.Tickets.Shared.IntegrationEvents;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Wolverine;

namespace FrituurApp.Backend.Tests.TestDoubles;

/// <summary>A real Wolverine host with only the kitchen messaging module; the use case is replaced by a recorder.</summary>
internal static class TicketsMessagingHost
{
    public const string StatusQueue = "ticket-status";

    public static async Task<IHost> Start(RecordingCreateTicketUseCase createTicket)
    {
        HostApplicationBuilder builder = Host.CreateApplicationBuilder();

        builder.Services.AddWolverine(options =>
        {
            options.ApplicationAssembly = typeof(TicketsMessagingHost).Assembly;
            // Give the outbound event a subscriber so the test can see where it goes.
            options.PublishMessage<TicketStatusChangedIntegrationEvent>().ToLocalQueue(StatusQueue);
        });

        builder.Services.AddTicketsIntegrationEventModule(TestConfiguration.Create());
        builder.Services.AddSingleton<IUseCase<CreateTicketFromPaymentInput, TicketData>>(createTicket);
        builder.Services.AddScoped<IPolicy<TicketStatusChanged>, WhenTicketStatusChangedPublishIntegrationEvent>();

        IHost host = builder.Build();
        await host.StartAsync();
        return host;
    }
}
