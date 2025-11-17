using System.Text.RegularExpressions;

namespace AutoMarket.Domain.ValueObjects;

public partial record SKU
{
    public string Value { get; init; }

    private SKU(string value)
    {
        Value = value;
    }

    public static SKU Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("SKU cannot be empty", nameof(value));

        value = value.Trim().ToUpperInvariant();

        if (value.Length < 3 || value.Length > 50)
            throw new ArgumentException("SKU must be between 3 and 50 characters", nameof(value));

        if (!SkuRegex().IsMatch(value))
            throw new ArgumentException("SKU can only contain alphanumeric characters, hyphens, and underscores", nameof(value));

        return new SKU(value);
    }

    [GeneratedRegex(@"^[A-Z0-9\-_]+$")]
    private static partial Regex SkuRegex();

    public override string ToString() => Value;
}
