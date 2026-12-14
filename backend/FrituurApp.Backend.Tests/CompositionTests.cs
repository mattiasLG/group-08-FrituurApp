using Aornis;
using FrituurApp.Backend.Tests.TestDoubles;
using FrituurApp.Inventory.Application.Contracts.Ports;
using FrituurApp.Inventory.Application.Items;
using FrituurApp.Inventory.Main.Modules.Application;
using FrituurApp.Inventory.Main.Modules.Messaging.DomainEvents;
using FrituurApp.Inventory.Main.Modules.Persistence.EntityFramework;
using FrituurApp.Orders.Application.Contracts.Data;
using FrituurApp.Orders.Application.Contracts.Ports;
using FrituurApp.Orders.Application.Orders;
using FrituurApp.Orders.Main.Modules.Application;
using FrituurApp.Orders.Main.Modules.Messaging.DomainEvents;
using FrituurApp.Orders.Main.Modules.Persistence.EntityFramework;
using FrituurApp.Payments.Application.Contracts.Data;
using FrituurApp.Payments.Application.Contracts.Ports;
using FrituurApp.Payments.Application.Payments;
using FrituurApp.Payments.Domain.Payments.Events;
using FrituurApp.Payments.Main.Modules.Application;
using FrituurApp.Payments.Main.Modules.ExternalServices;
using FrituurApp.Payments.Main.Modules.Messaging.DomainEvents;
using FrituurApp.Payments.Main.Modules.Persistence.EntityFramework;
using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Tickets.Application.Contracts.Data;
using FrituurApp.Tickets.Application.Contracts.Ports;
using FrituurApp.Tickets.Application.Tickets;
using FrituurApp.Tickets.Domain.Tickets.Events;
using FrituurApp.Tickets.Main.Modules.Application;
using FrituurApp.Tickets.Main.Modules.Messaging.DomainEvents;
using FrituurApp.Tickets.Main.Modules.Messaging.IntegrationEvents;
using FrituurApp.Tickets.Infrastructure.Messaging.IntegrationEvents.Publishers;
using Wolverine;
using FrituurApp.Tickets.Main.Modules.Persistence.EntityFramework;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FrituurApp.Backend.Tests;

public sealed class CompositionTests
{
    [Fact]
    public async Task MainModulesResolveUseCasesPoliciesAndScopedUnitsOfWorkWithoutConnectingToDatabase()
    {
        IConfiguration configuration = TestConfiguration.Create();
        ServiceCollection services = new();
        services.AddSingleton(configuration);
        services.AddLogging();

        services
            .AddInventoryApplicationModule(configuration)
            .AddInventoryDomainEventModule(configuration)
            .AddInventoryEFCoreModule(configuration)
            .AddOrdersApplicationModule(configuration)
            .AddOrdersDomainEventModule(configuration)
            .AddOrdersEFCoreModule(configuration)
            .AddPaymentsApplicationModule(configuration)
            .AddPaymentsDomainEventModule(configuration)
            .AddPaymentsEFCoreModule(configuration)
            .AddPaymentsExternalServicesModule(configuration)
            .AddTicketsApplicationModule(configuration)
            .AddTicketsDomainEventModule(configuration)
            .AddTicketsEFCoreModule(configuration)
            .AddTicketsIntegrationEventModule(configuration);

        // Normally added once by the root Main for the whole host.
        services.AddWolverine(options => options.ApplicationAssembly = typeof(CompositionTests).Assembly);

        // Normally provided by the root Main (anti-corruption layer to Inventory).
        services.AddScoped<ICatalogReader, EmptyCatalogReader>();

        await using ServiceProvider provider = services.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateScopes = true,
            ValidateOnBuild = true
        });
        await using AsyncServiceScope first = provider.CreateAsyncScope();
        await using AsyncServiceScope second = provider.CreateAsyncScope();

        Assert.NotNull(first.ServiceProvider.GetRequiredService<IUseCase<AddItemInput, Guid>>());
        Assert.NotNull(first.ServiceProvider.GetRequiredService<IUseCase<GetAllOrdersInput, IReadOnlyList<OrderData>>>());
        Assert.NotNull(first.ServiceProvider.GetRequiredService<IUseCase<MakePaymentInput, PaymentData>>());
        Assert.NotNull(first.ServiceProvider.GetRequiredService<IUseCase<GetPaymentInput, Optional<PaymentData>>>());
        Assert.NotNull(first.ServiceProvider.GetRequiredService<IUseCase<OpenTicketInput, TicketData>>());

        Assert.Single(first.ServiceProvider.GetServices<IPolicy<PaymentSucceeded>>());
        Assert.Single(first.ServiceProvider.GetServices<IPolicy<TicketStatusChanged>>());
        Assert.IsType<WolverineTicketStatusPublisher>(first.ServiceProvider.GetRequiredService<ITicketStatusPublisher>());

        AssertScoped<IInventoryUnitOfWork>();
        AssertScoped<IOrdersUnitOfWork>();
        AssertScoped<IPaymentsUnitOfWork>();
        AssertScoped<ITicketsUnitOfWork>();

        void AssertScoped<T>() where T : class
        {
            T instance = first.ServiceProvider.GetRequiredService<T>();
            Assert.Same(instance, first.ServiceProvider.GetRequiredService<T>());
            Assert.NotSame(instance, second.ServiceProvider.GetRequiredService<T>());
        }
    }
}
