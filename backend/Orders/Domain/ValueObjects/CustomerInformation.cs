namespace FrituurApp.Orders.Domain.ValueObjects;

public sealed record CustomerInformation
{
    public string Name { get; }
    public string Email { get; }

    private CustomerInformation(string name, string email)
    {
        Name = name;
        Email = email;
    }

    public static CustomerInformation Create(string name, string email)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Customer name is required.");

        if (string.IsNullOrWhiteSpace(email) ||
            !email.Contains('@'))
            throw new ArgumentException("A valid email is required.");

        return new CustomerInformation(name.Trim(), email.Trim());
    }
}