using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Tickets.Application.Contracts.Data;
using FrituurApp.Tickets.Application.Contracts.Ports;
using FrituurApp.Tickets.Application.Tickets;
using FrituurApp.Tickets.Infrastructure.Messaging.IntegrationEvents;
using Microsoft.Extensions.DependencyInjection;
using Wolverine;

namespace FrituurApp.Tickets.Main.Modules.Messaging.IntegrationEvents;

public static class TicketsIntegrationEventModule
{
    public static IServiceCollection AddTicketsIntegrationEventModule(this IServiceCollection services)
    {
        services.ConfigureWolverine(options =>
        {
            // Wolverine only scans the host assembly by default: let it find the kitchen message handlers too.
            options.Discovery.IncludeAssembly(typeof(WhenOrderPaidCreateTicket).Assembly);

            // The use case depends on the EF Core unit of work, so let the container build it.
            options.CodeGeneration.AlwaysUseServiceLocationFor<IUseCase<CreateTicketFromPaymentInput, TicketData>>();
        });

        return services.AddScoped<ITicketStatusPublisher, WolverineTicketStatusPublisher>();
    }
}
