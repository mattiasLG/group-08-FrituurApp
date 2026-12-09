using System.Reflection;
using FrituurApp.Shared.Domain;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Configuration.Converters;

/*
    Generic converter for ValueObjects with exactly one readable property.
    Converts between the ValueObject type and its underlying property type.
*/
public class SinglePropertyValueObjectConverter<TValueObject, TValue> : ValueConverter<TValueObject, TValue>
    where TValueObject : ValueObject
{
    private static readonly PropertyInfo _valueProperty = GetValueProperty();
    private static readonly Func<TValue, TValueObject> _fromValue = CreateFromValue();

    public SinglePropertyValueObjectConverter()
        : base(
            valueObject => ToProvider(valueObject),
            value => FromProvider(value)
        )
    {
    }

    private static TValue ToProvider(TValueObject valueObject)
    {
        object? value = _valueProperty.GetValue(valueObject);
        return value is TValue castValue
            ? castValue
            : throw new InvalidOperationException(
                $"{typeof(TValueObject).Name}.{_valueProperty.Name} must be assignable to {typeof(TValue).Name}."
            );
    }

    private static TValueObject FromProvider(TValue value) => _fromValue(value);

    private static PropertyInfo GetValueProperty()
    {
        PropertyInfo[] properties = typeof(TValueObject)
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(property => property.CanRead)
            .ToArray();

        if (properties.Length != 1)
            throw new InvalidOperationException(
                $"{typeof(TValueObject).Name} must have exactly one readable property."
            );

        PropertyInfo valueProperty = properties[0];
        if (valueProperty.PropertyType != typeof(TValue))
            throw new InvalidOperationException(
                $"{typeof(TValueObject).Name}.{valueProperty.Name} must be of type {typeof(TValue).Name}."
            );

        return valueProperty;
    }

    private static Func<TValue, TValueObject> CreateFromValue()
    {
        MethodInfo? createMethod = typeof(TValueObject).GetMethod(
            "Create",
            BindingFlags.Public | BindingFlags.Static,
            binder: null,
            types: [typeof(TValue)],
            modifiers: null
        );

        if (createMethod is not null)
            return value => (TValueObject)createMethod.Invoke(null, [value])!;

        MethodInfo? fromMethod = typeof(TValueObject).GetMethod(
            "From",
            BindingFlags.Public | BindingFlags.Static,
            binder: null,
            types: [typeof(TValue)],
            modifiers: null
        );

        if (fromMethod is not null)
            return value => (TValueObject)fromMethod.Invoke(null, [value])!;

        ConstructorInfo? constructor = typeof(TValueObject).GetConstructor(
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
            binder: null,
            types: [typeof(TValue)],
            modifiers: null
        );

        if (constructor is not null)
            return value => (TValueObject)constructor.Invoke([value]);

        throw new InvalidOperationException(
            $"{typeof(TValueObject).Name} must expose Create({typeof(TValue).Name}), From({typeof(TValue).Name}), or a matching constructor."
        );
    }
}
