using System.Reflection;
using FrituurApp.Inventory.Application.Items;
using FrituurApp.Inventory.Domain.Items;
using FrituurApp.Orders.Application.UseCases.GetAllOrders;
using FrituurApp.Orders.Domain.Entities;
using FrituurApp.Shared.Domain;
using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Tickets.Application.UseCases.OpenTicket;
using FrituurApp.Tickets.Domain.Entities;

namespace FrituurApp.Backend.Tests;

public sealed class ArchitectureTests
{
    public static IEnumerable<object[]> DomainAssemblies =>
        new[] { typeof(Item), typeof(Order), typeof(Ticket), typeof(AggregateRoot) }
            .Select(type => new object[] { type.Assembly });

    public static IEnumerable<object[]> ApplicationAssemblies =>
        new[] { typeof(AddItem), typeof(GetAllOrdersUseCase), typeof(OpenTicketUseCase), typeof(IUnitOfWork) }
            .Select(type => new object[] { type.Assembly });

    [Theory]
    [MemberData(nameof(DomainAssemblies))]
    public void DomainHasNoApplicationInfrastructureOrFrameworkDependency(Assembly assembly)
    {
        Assert.DoesNotContain(assembly.GetReferencedAssemblies(), reference =>
            reference.Name!.Contains(".Application") ||
            reference.Name.Contains(".Infrastructure") ||
            reference.Name.StartsWith("Microsoft.EntityFrameworkCore") ||
            reference.Name.StartsWith("Microsoft.AspNetCore") ||
            reference.Name.StartsWith("Microsoft.Extensions.DependencyInjection") ||
            reference.Name == "FrituurApp.Shared");
    }

    [Theory]
    [MemberData(nameof(ApplicationAssemblies))]
    public void ApplicationHasNoInfrastructureOrDiDependencyAndDoesNotUseRepositories(Assembly assembly)
    {
        Assert.DoesNotContain(assembly.GetReferencedAssemblies(), reference =>
            reference.Name!.Contains(".Infrastructure") ||
            reference.Name.StartsWith("Microsoft.EntityFrameworkCore") ||
            reference.Name.StartsWith("Microsoft.AspNetCore") ||
            reference.Name.StartsWith("Microsoft.Extensions.DependencyInjection") ||
            reference.Name == "FrituurApp.Shared");

        foreach (var type in assembly.GetTypes())
        {
            Assert.False(IsRepository(type), $"Repository type declared in Application: {type}");
            var dependencies = type.GetConstructors()
                .SelectMany(ctor => ctor.GetParameters()).Select(parameter => parameter.ParameterType)
                .Concat(type.GetFields(BindingFlags.Instance | BindingFlags.Static |
                    BindingFlags.Public | BindingFlags.NonPublic).Select(field => field.FieldType))
                .Concat(type.GetProperties().Select(property => property.PropertyType));
            Assert.DoesNotContain(dependencies, IsRepository);
        }
    }

    private static bool IsRepository(Type type) =>
        type.Name.Contains("Repository") ||
        (type.IsGenericType && type.GetGenericArguments().Any(IsRepository));
}
