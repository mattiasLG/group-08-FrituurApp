using FrituurApp.Shared.Domain;

namespace FrituurApp.Payments.Domain.Payments;

/// <summary>A payment business rule was violated.</summary>
public class PaymentDomainException(string message) : DomainException(message);
