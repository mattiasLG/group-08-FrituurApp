using FrituurApp.Payments.Application.Contracts.Data;

namespace FrituurApp.Payments.Application.Contracts.Ports;

public interface IGetAllPayments
{
    Task<IReadOnlyList<PaymentData>> Fetch();
}

public interface IGetPaymentById
{
    Task<PaymentData> Fetch(Guid paymentId);
}

public interface IGetPaymentByOrderId
{
    Task<PaymentData> Fetch(Guid orderId);
}