namespace AutoMarket.Domain.ValueObjects;

public record VehicleId(Guid Value)
{
    public static VehicleId New() => new(Guid.NewGuid());
    public static VehicleId From(Guid value) => new(value);

    public override string ToString() => Value.ToString();
}
