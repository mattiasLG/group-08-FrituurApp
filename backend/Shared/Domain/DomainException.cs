namespace FrituurApp.Shared.Domain;

/// <summary>A business rule was violated. Mapped to HTTP 400 by the global exception handler.</summary>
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
