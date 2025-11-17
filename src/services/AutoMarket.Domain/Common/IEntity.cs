namespace AutoMarket.Domain.Common;

public interface IEntity<TId>
{
    TId Id { get; }
    DateTime CreatedAt { get; }
    DateTime UpdatedAt { get; }
}
