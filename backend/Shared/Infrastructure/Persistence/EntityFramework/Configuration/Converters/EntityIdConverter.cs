using System.Reflection;
using Microsoft.EntityFrameworkCore;
using FrituurApp.Shared.Domain;

namespace FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Configuration.Converters;

public static class EntityIdConverter
{
    public static void AddConventions(ModelConfigurationBuilder configurationBuilder, Assembly domainAssembly)
    {
        var entityIdTypes = domainAssembly
            .GetTypes()
            .Where(type =>
                type.IsValueType &&
                !type.IsAbstract &&
                type.IsAssignableTo(typeof(IEntityId))
            );

        foreach (var type in entityIdTypes)
        {
            var converterType = typeof(EntityIdConverter<>).MakeGenericType(type);
            configurationBuilder.Properties(type).HaveConversion(converterType);
        }
    }
}
