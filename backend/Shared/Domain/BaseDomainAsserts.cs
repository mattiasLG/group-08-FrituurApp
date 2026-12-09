namespace FrituurApp.Shared.Domain;

/// <summary>Guard clauses that throw a specific <see cref="DomainException"/> type.</summary>
public static class BaseDomainAsserts
{
    public static void EnsureNotEmpty<T>(string value) where T : DomainException, new()
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new T();
    }

    public static void EnsureNotEmpty<T>(object value) where T : DomainException, new()
    {
        if (value == null)
            throw new T();
    }

    public static void EnsureNotEmpty(object value, string objectName)
    {
        if (value == null)
            throw new ObjectIsNull(objectName);
    }

    public static void EnsureNotNegative<T>(int value) where T : DomainException, new()
    {
        if (value < 0)
            throw new T();
    }

    public static void EnsureNotNegative<T>(decimal value) where T : DomainException, new()
    {
        if (value < 0)
            throw new T();
    }

    public static void EnsureListNotEmpty<T, TItem>(List<TItem> list) where T : DomainException, new()
    {
        if (list == null || list.Count == 0)
            throw new T();
    }
}
