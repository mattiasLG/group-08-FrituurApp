using FrituurApp.Shared.Domain;

namespace FrituurApp.Payments.Domain.Payments;

public readonly record struct PaymentId(Guid Value) : IEntityId;
