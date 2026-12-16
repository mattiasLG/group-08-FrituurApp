using System.Net.Mail;
using FrituurApp.Shared.Domain.ValueObjects;

namespace FrituurApp.Shared.Domain;

public static class BaseDomainAsserts
{
    public static void EnsureNotEmpty<T>(
        string value
    ) where T : DomainException, new()
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new T();
    }
    public static void EnsureNotEmpty<T>(
        object value
    ) where T : DomainException, new()
    {
        if (value == null)
            throw new T();
    }

    public static void EnsureNotEmpty(
        object value,
        string _object
    )
    {
        if (value == null)
            throw new ObjectIsNull(_object);
    }

    public static void EnsureNotNegative<T>(
        int value
    ) where T : DomainException, new()
    {
        if (value < 0)
            throw new T();
    }

    public static void EnsureNotNegative<T>(
        decimal value
    ) where T : DomainException, new()
    {
        if (value < 0)
            throw new T();
    }


    public static void EnsureListNotEmpty<T, L>(
        List<L> list
    ) where T : DomainException, new()
    {
        if (list == null || list.Count == 0)
            throw new T();
    }


    public static void EnsureEmailIsValid(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new InvalidEmailException(email);

        try
        {
            var mailAddress = new MailAddress(email);

            if (mailAddress.Address != email)
                throw new InvalidEmailException(email);
        }
        catch (FormatException)
        {
            throw new InvalidEmailException(email);
        }
    }
}

public static class LocalizedTextAsserts
{

    public static void EnsureLocalizedTextIsCorrect(IReadOnlyDictionary<Language, string> text)
    {
        ArgumentNullException.ThrowIfNull(text);

        List<Language> missingLanguages = Enum.GetValues<Language>()
            .Except(text.Keys)
            .ToList();

        if (missingLanguages.Count > 0)
        {
            throw new InvalidLocalizedTextException(missingLanguages);
        }
    }
}


public sealed class ObjectIsNull : DomainException
{
    public ObjectIsNull(string _object) : base($"{_object} is null.") { }
}

public sealed class InvalidLanguageException(string language)
    : DomainException(
        $"The language '{language}' is not supported. " +
        $"Supported languages: {string.Join(", ", Enum.GetNames<Language>())}."
    );


public class DomainException : Exception
{
    public DomainException()
    {
    }

    public DomainException(string message)
        : base(message)
    {
    }

    public DomainException(string message, Exception inner)
        : base(message, inner)
    {
    }
}

public sealed class InvalidLocalizedTextException(List<Language> missingLanguages) : DomainException($"Missing localized text for: {string.Join(", ", missingLanguages)}")
{
}

public sealed class InvalidEmailException(string email)
    : DomainException($"The email address '{email}' is invalid.")
{
}

public sealed class InvalidPriceException : DomainException
{
    public InvalidPriceException() : base("Negative price has been passed") { }
}
