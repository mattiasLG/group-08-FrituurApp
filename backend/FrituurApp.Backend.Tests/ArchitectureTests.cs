using System.Reflection;
using FrituurApp.Inventory.Application.Items;
using FrituurApp.Inventory.Domain.Items;
using FrituurApp.Orders.Application.Orders;
using FrituurApp.Orders.Domain.Orders;
using FrituurApp.Payments.Application.Payments;
using FrituurApp.Payments.Domain.Payments;
using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Shared.Domain;
using FrituurApp.Shared.Exceptions;
using FrituurApp.Tickets.Application.Tickets;
using FrituurApp.Tickets.Domain.Tickets;

namespace FrituurApp.Backend.Tests;

public sealed class ArchitectureTests
{
    public static IEnumerable<object[]> DomainAssemblies =>
        new[] { typeof(Item), typeof(Order), typeof(Payment), typeof(Ticket), typeof(AggregateRoot<>) }
            .Select(type => new object[] { type.Assembly });

    public static IEnumerable<object[]> ApplicationAssemblies =>
        new[] { typeof(AddItem), typeof(GetAllOrders), typeof(MakePayment), typeof(OpenTicket), typeof(IUnitOfWork) }
            .Select(type => new object[] { type.Assembly });

    [Theory]
    [MemberData(nameof(DomainAssemblies))]
    public void DomainHasNoApplicationInfrastructureOrFrameworkDependency(Assembly assembly)
    {
        Assert.DoesNotContain(assembly.GetReferencedAssemblies(), reference =>
            reference.Name!.Contains(".Application") ||
            reference.Name.Contains(".Infrastructure") ||
            IsFramework(reference) ||
            reference.Name == "FrituurApp.Shared");
    }

    [Theory]
    [MemberData(nameof(ApplicationAssemblies))]
    public void ApplicationUsesPortsWithoutInjectingRepositoriesOrDependingOnInfrastructure(Assembly assembly)
    {
        Assert.DoesNotContain(assembly.GetReferencedAssemblies(), reference =>
            reference.Name!.Contains(".Infrastructure") || IsFramework(reference));

        foreach (Type type in assembly.GetTypes())
        {
            Assert.False(IsRepository(type), $"Repository type declared in Application: {type}");

            IEnumerable<Type> dependencies = type.GetConstructors()
                .SelectMany(ctor => ctor.GetParameters())
                .Select(parameter => parameter.ParameterType);

            Assert.DoesNotContain(dependencies, IsRepository);
        }
    }

    [Fact]
    public void SharedOnlyHoldsExceptionsAndLoggingWithoutFrameworkDependencies()
    {
        Assembly shared = typeof(NotFoundException).Assembly;

        Assert.DoesNotContain(shared.GetReferencedAssemblies(), IsFramework);
        Assert.All(shared.GetTypes().Where(type => type.Namespace is not null), type =>
            Assert.True(
                type.Namespace!.StartsWith("FrituurApp.Shared.Exceptions") ||
                type.Namespace.StartsWith("FrituurApp.Shared.Logging"),
                $"{type} does not belong in FrituurApp.Shared."));
    }

    private static bool IsFramework(AssemblyName reference) =>
        reference.Name!.StartsWith("Microsoft.EntityFrameworkCore") ||
        reference.Name.StartsWith("Microsoft.AspNetCore") ||
        reference.Name.StartsWith("Microsoft.Extensions.DependencyInjection");

    private static bool IsRepository(Type type) =>
        type.Name.Contains("Repository") ||
        (type.IsGenericType && type.GetGenericArguments().Any(IsRepository));
}
