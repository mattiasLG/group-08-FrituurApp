using FrituurApp.Orders.Domain.Orders.DomainExceptions;
using FrituurApp.Shared.Domain;

namespace FrituurApp.Orders.Domain.Orders.ValueObjects;

public enum OrderStatusState
{
    Pending,
    PendingPayment,
    Paying,
    Preparing,
    Done,
    Cancelled
}
public sealed record OrderStatus(OrderStatusState State) : ValueObject
{
    public static OrderStatus New(string state)
{
    return state switch
    {
        nameof(OrderStatusState.Pending) => Pending(),
        nameof(OrderStatusState.PendingPayment) => PendingPayment(),
        nameof(OrderStatusState.Paying) => Paying(),
        nameof(OrderStatusState.Preparing) => Preparing(),
        nameof(OrderStatusState.Done) => Done(),
        nameof(OrderStatusState.Cancelled) => Cancelled(),
        _ => throw new InvalidOrderStatusException(state)
    };
}

    public static OrderStatus New(OrderStatusState state)
    {
        return state switch
        {
            OrderStatusState.Pending => Pending(),
            OrderStatusState.PendingPayment => PendingPayment(),
            OrderStatusState.Paying => Paying(),
            OrderStatusState.Preparing => Preparing(),
            OrderStatusState.Done => Done(),
            OrderStatusState.Cancelled => Cancelled(),
            _ => throw new InvalidOrderStatusException(state.ToString()),
        };
    }

    public static OrderStatus PendingPayment()
    {
        return new OrderStatus(OrderStatusState.PendingPayment);
    }

    public static OrderStatus Paying()
{
    return new OrderStatus(OrderStatusState.Paying);
}

    public static OrderStatus Pending()
    {
        return new OrderStatus(OrderStatusState.Pending);
    }

    public static OrderStatus Preparing()
    {
        return new OrderStatus(OrderStatusState.Preparing);
    }
    public static OrderStatus Done()
    {
        return new OrderStatus(OrderStatusState.Done);
    }
    public static OrderStatus Cancelled()
    {
        return new OrderStatus(OrderStatusState.Cancelled);
    }
}