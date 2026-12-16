using System.Net.Mail;

namespace FrituurApp.Accounts.Domain.Accounts;

/// <summary>An e-mail address, stored trimmed and in lower case so it can be used to log in.</summary>
public sealed record EmailAddress
{
    public const int MaxLength = 254;

    public string Value { get; }

    private EmailAddress(string value)
    {
        Value = value;
    }

    public static EmailAddress Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new AccountDomainException("An e-mail address is required.");

        string normalized = value.Trim().ToLowerInvariant();

        if (normalized.Length > MaxLength
            || !MailAddress.TryCreate(normalized, out MailAddress? parsed)
            || parsed.Address != normalized)
            throw new AccountDomainException("The e-mail address is not valid.");

        return new EmailAddress(normalized);
    }

    public override string ToString() => Value;
}
