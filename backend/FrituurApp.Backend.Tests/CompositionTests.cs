using FrituurApp.Orders.Application.DTOs;
using FrituurApp.Tickets.Application.DTOs;
using FrituurApp.Inventory.Application.Contracts.Ports;
using FrituurApp.Inventory.Application.Items;
using FrituurApp.Inventory.Main.Modules.Application;
using FrituurApp.Inventory.Main.Modules.Persistence.EntityFramework;
using FrituurApp.Orders.Application.Ports;
using FrituurApp.Orders.Application.UseCases.GetAllOrders;
using FrituurApp.Orders.Infrastructure;
using FrituurApp.Orders.Main.Modules.Application;
using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Tickets.Application.Ports;
using FrituurApp.Tickets.Application.UseCases.OpenTicket;
using FrituurApp.Tickets.Main;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FrituurApp.Backend.Tests;

public sealed class CompositionTests
{
    [Fact]
    public void MainModulesResolveUseCasesAndScopedUnitsOfWorkWithoutConnectingToDatabase()
    {
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Database:Provider"] = "PostgreSQL",
            ["Database:ConnectionString"] = "Host=localhost;Database=unused;Username={username};Password={password}",
            ["Database:Username"] = "unused",
            ["Database:Password"] = "unused"
        }).Build();
        var services = new ServiceCollection();
        services.AddSingleton<IConfiguration>(configuration);
        services.AddLogging();
        services.AddInventoryApplicationModule(configuration);
        services.AddInventoryEFCoreServices(configuration);
        services.AddOrdersApplicationModule();
        services.AddOrdersInfrastructure(configuration);
        services.AddTicketsModule(configuration);

        using var provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true });
        using var first = provider.CreateScope();
        using var second = provider.CreateScope();

        Assert.NotNull(first.ServiceProvider.GetRequiredService<IUseCase<AddItemInput, Guid>>());
        Assert.NotNull(first.ServiceProvider.GetRequiredService<IUseCase<GetAllOrdersQuery, IReadOnlyList<OrderDetailsDto>>>());
        Assert.NotNull(first.ServiceProvider.GetRequiredService<IUseCase<OpenTicketCommand, TicketDto>>());
        AssertScoped<IInventoryUnitOfWork>();
        AssertScoped<IOrdersUnitOfWork>();
        AssertScoped<ITicketsUnitOfWork>();

        void AssertScoped<T>() where T : class
        {
            var instance = first.ServiceProvider.GetRequiredService<T>();
            Assert.Same(instance, first.ServiceProvider.GetRequiredService<T>());
            Assert.NotSame(instance, second.ServiceProvider.GetRequiredService<T>());
        }
    }
}
