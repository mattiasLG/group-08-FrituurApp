using Aornis;
using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Shared.Infrastructure.Messaging.DomainEvents;
using FrituurApp.Tickets.Application.Contracts.Data;
using FrituurApp.Tickets.Application.Tickets;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FrituurApp.Tickets.Main.Modules.Application;

public static class ApplicationModule
{
    public static IServiceCollection AddTicketsApplicationModule(
        this IServiceCollection services,
        IConfiguration _configuration
    )
    {
        services.TryAddSingleton(TimeProvider.System);

        // Command use cases
        services.AddScoped<IUseCase<CreateTicketFromPaymentInput, TicketData>, CreateTicketFromPayment>();
        services.AddScoped<IUseCase<OpenTicketInput, TicketData>, OpenTicket>();
        services.AddScoped<IUseCase<CloseTicketInput, TicketData>, CloseTicket>();

        // Query use cases
        services.AddScoped<IUseCase<GetActiveTicketsInput, IReadOnlyList<TicketData>>, GetActiveTickets>();
        services.AddScoped<IUseCase<GetTicketByIdInput, Optional<TicketData>>, GetTicketById>();

        // Policies
        services.AddPolicies(typeof(OpenTicket).Assembly);

        return services;
    }
}
