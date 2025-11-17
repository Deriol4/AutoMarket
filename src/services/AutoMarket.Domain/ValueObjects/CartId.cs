namespace AutoMarket.Domain.ValueObjects;

public record CartId(Guid Value)
{
    public static CartId New() => new(Guid.NewGuid());
    public static CartId From(Guid value) => new(value);

    public override string ToString() => Value.ToString();
}
