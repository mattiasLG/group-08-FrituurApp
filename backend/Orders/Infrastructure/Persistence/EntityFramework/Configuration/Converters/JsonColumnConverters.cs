using System.Text.Json;
using FrituurApp.Orders.Domain.Orders.ValueObjects;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace FrituurApp.Orders.Infrastructure.Persistence.EntityFramework.Configuration.Converters;

/// <summary>Converters for the jsonb columns when they are read into plain read models.</summary>
public static class JsonColumnConverters
{
    public static readonly ValueConverter<Dictionary<string, string>, string> Translations = new(
        value => JsonSerializer.Serialize(value, (JsonSerializerOptions?)null),
        json => JsonSerializer.Deserialize<Dictionary<string, string>>(json, (JsonSerializerOptions?)null) ?? new());

    public static readonly ValueComparer<Dictionary<string, string>> TranslationsComparer = new(
        (first, second) => first!.Count == second!.Count && !first.Except(second).Any(),
        value => value.Aggregate(0, (hash, entry) => HashCode.Combine(hash, entry.Key, entry.Value)),
        value => new Dictionary<string, string>(value));

    // The write side stores allergens as their enum numbers; the read model exposes their names.
    public static readonly ValueConverter<List<string>, string> AllergenNames = new(
        names => JsonSerializer.Serialize(names.Select(name => Enum.Parse<Allergen>(name)).ToList(), (JsonSerializerOptions?)null),
        json => (JsonSerializer.Deserialize<List<Allergen>>(json, (JsonSerializerOptions?)null) ?? new())
            .Select(allergen => allergen.ToString())
            .ToList());

    public static readonly ValueComparer<List<string>> NamesComparer = new(
        (first, second) => first!.SequenceEqual(second!),
        value => value.Aggregate(0, (hash, name) => HashCode.Combine(hash, name)),
        value => value.ToList());
}
