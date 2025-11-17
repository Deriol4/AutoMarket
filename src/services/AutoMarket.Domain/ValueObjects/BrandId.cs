namespace AutoMarket.Domain.ValueObjects;

public record BrandId(Guid Value)
{
    public static BrandId New() => new(Guid.NewGuid());
    public static BrandId From(Guid value) => new(value);

    public override string ToString() => Value.ToString();
}
