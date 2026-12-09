using System.Reflection;
using FrituurApp.Shared.Domain;
using Microsoft.EntityFrameworkCore;

namespace FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Configuration.Converters;

public static class SinglePropertyValueObjectConverter
{
    public static void AddConventions(ModelConfigurationBuilder configurationBuilder, Assembly domainAssembly)
    {
        var valueObjectTypes = domainAssembly
            .GetTypes()
            .Where(type =>
                type.IsClass &&
                !type.IsAbstract &&
                type.IsAssignableTo(typeof(ValueObject))
            );

        foreach (var type in valueObjectTypes)
        {
            PropertyInfo[] properties = type
                .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(property => property.CanRead)
                .ToArray();

            if (properties.Length != 1)
                continue;

            Type valueType = properties[0].PropertyType;

            if (!CanCreateFromValue(type, valueType))
                continue;

            var converterType = typeof(SinglePropertyValueObjectConverter<,>).MakeGenericType(type, valueType);
            configurationBuilder.Properties(type).HaveConversion(converterType);
        }
    }

    private static bool CanCreateFromValue(Type valueObjectType, Type valueType)
    {
        bool hasCreateMethod = valueObjectType.GetMethod(
            "Create",
            BindingFlags.Public | BindingFlags.Static,
            binder: null,
            types: [valueType],
            modifiers: null
        ) is not null;

        if (hasCreateMethod)
            return true;

        bool hasFromMethod = valueObjectType.GetMethod(
            "From",
            BindingFlags.Public | BindingFlags.Static,
            binder: null,
            types: [valueType],
            modifiers: null
        ) is not null;

        if (hasFromMethod)
            return true;

        return valueObjectType.GetConstructor(
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
            binder: null,
            types: [valueType],
            modifiers: null
        ) is not null;
    }
}
