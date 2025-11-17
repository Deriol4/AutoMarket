namespace AutoMarket.Domain.Exceptions;

public class InvalidPriceException : DomainException
{
    public InvalidPriceException(string message) : base(message)
    {
    }

    public InvalidPriceException()
        : base("Price must be greater than zero")
    {
    }
}
