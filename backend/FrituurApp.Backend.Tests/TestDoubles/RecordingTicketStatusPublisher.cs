using FrituurApp.Tickets.Application.Contracts.Ports;
using FrituurApp.Tickets.Shared.IntegrationEvents;

namespace FrituurApp.Backend.Tests.TestDoubles;

internal sealed class RecordingTicketStatusPublisher(List<string> steps) : ITicketStatusPublisher
{
    public List<TicketStatusChangedIntegrationEvent> Messages { get; } = [];
    public bool Fail { get; set; }

    public async Task Publish(TicketStatusChangedIntegrationEvent message, CancellationToken cancellationToken = default)
    {
        await Task.Yield(); // The entire policy must be awaited by SaveChangesAsync.
        Messages.Add(message);

        if (Fail)
            throw new InvalidOperationException("Publisher failure.");

        steps.Add("publish:" + message.Status);
    }
}
