using AutoMarket.Domain.Enumerations;

namespace AutoMarket.Domain.Exceptions;

public class OrderCannotBeCancelledException : DomainException
{
    public OrderCannotBeCancelledException(OrderStatus currentStatus)
        : base($"Order cannot be cancelled in {currentStatus} status")
    {
    }

    public OrderCannotBeCancelledException(string message) : base(message)
    {
    }
}
