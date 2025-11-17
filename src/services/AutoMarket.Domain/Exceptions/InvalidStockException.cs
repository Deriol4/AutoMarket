namespace AutoMarket.Domain.Exceptions;

public class InvalidStockException : DomainException
{
    public InvalidStockException(string message) : base(message)
    {
    }

    public InvalidStockException(int requested, int available)
        : base($"Insufficient stock. Requested: {requested}, Available: {available}")
    {
    }
}
