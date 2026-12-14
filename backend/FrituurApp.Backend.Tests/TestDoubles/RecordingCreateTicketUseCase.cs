using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Tickets.Application.Contracts.Data;
using FrituurApp.Tickets.Application.Tickets;

namespace FrituurApp.Backend.Tests.TestDoubles;

internal sealed class RecordingCreateTicketUseCase : IUseCase<CreateTicketFromPaymentInput, TicketData>
{
    public List<CreateTicketFromPaymentInput> Inputs { get; } = [];

    public Task<TicketData> Execute(CreateTicketFromPaymentInput input, CancellationToken cancellationToken = default)
    {
        Inputs.Add(input);
        return Task.FromResult(new TicketData { OrderId = input.OrderId, OrderNumber = input.OrderNumber });
    }
}
