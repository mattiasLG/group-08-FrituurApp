using FrituurApp.Shared.Domain;

namespace FrituurApp.Orders.Domain.Orders;

/// <summary>An order business rule was violated.</summary>
public class OrderDomainException(string message) : DomainException(message);
