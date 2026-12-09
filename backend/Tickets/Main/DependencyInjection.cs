using FrituurApp.Shared.Infrastructure.Messaging.DomainEvents;
using FrituurApp.Tickets.Application.Common;
using FrituurApp.Tickets.Domain.Events;
using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Tickets.Application.DTOs;
using FrituurApp.Tickets.Application.UseCases.CloseTicket;
using FrituurApp.Tickets.Application.UseCases.CreateTicketFromPayment;
using FrituurApp.Tickets.Application.UseCases.GetActiveTickets;
using FrituurApp.Tickets.Application.UseCases.GetTicketById;
using FrituurApp.Tickets.Application.UseCases.OpenTicket;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FrituurApp.Tickets.Main;

public static class DependencyInjection
{
    public static IServiceCollection AddTicketsApplication(this IServiceCollection services)
    {
        services.AddDomainEventServices();
        services.AddScoped<IPolicy<TicketStatusChangedEvent>, PublishTicketStatusChanges>();
        services.TryAddSingleton(TimeProvider.System);

        services.AddScoped<IUseCase<CreateTicketFromPaymentCommand, TicketDto>, CreateTicketFromPaymentUseCase>();
        services.AddScoped<IUseCase<OpenTicketCommand, TicketDto>, OpenTicketUseCase>();
        services.AddScoped<IUseCase<CloseTicketCommand, TicketDto>, CloseTicketUseCase>();
        services.AddScoped<IUseCase<GetActiveTicketsQuery, IReadOnlyList<TicketDto>>, GetActiveTicketsUseCase>();
        services.AddScoped<IUseCase<GetTicketByIdQuery, TicketDto>, GetTicketByIdUseCase>();

        return services;
    }
}
