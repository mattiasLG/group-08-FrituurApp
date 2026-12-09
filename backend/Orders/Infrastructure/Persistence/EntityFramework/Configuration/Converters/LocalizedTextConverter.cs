
using System.Text.Json;
using FrituurApp.Orders.Domain.Orders.ValueObjects;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace FrituurApp.Orders.Infrastructure.Persistence.EntityFramework.Configuration.Converters;

public sealed class LocalizedTextConverter
    : ValueConverter<LocalizedText, string>
{
    public LocalizedTextConverter()
        : base(
            value => Serialize(value),
            json => Deserialize(json))
    {
    }

    private static string Serialize(LocalizedText value)
    {
        var translations = value.Values.ToDictionary(
            entry => entry.Key.ToString(),
            entry => entry.Value);

        return JsonSerializer.Serialize(translations);
    }

    private static LocalizedText Deserialize(string json)
    {
        var translations =
            JsonSerializer.Deserialize<Dictionary<string, string>>(json)
            ?? throw new InvalidOperationException(
                "Could not deserialize localized text.");

        var values = translations.ToDictionary(
            entry => Enum.Parse<Language>(entry.Key),
            entry => entry.Value);

        return LocalizedText.Create(values);
    }
}
