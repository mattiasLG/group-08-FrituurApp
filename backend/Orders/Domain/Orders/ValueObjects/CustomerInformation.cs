namespace FrituurApp.Orders.Domain.Orders.ValueObjects;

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
            throw new OrderDomainException("Customer name is required.");

        if (string.IsNullOrWhiteSpace(email) ||
            !email.Contains('@'))
            throw new OrderDomainException("A valid email is required.");

        return new CustomerInformation(name.Trim(), email.Trim());
    }
}