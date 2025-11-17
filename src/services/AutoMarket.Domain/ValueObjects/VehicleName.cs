namespace AutoMarket.Domain.ValueObjects;

public record VehicleName
{
    public string Make { get; init; }
    public string Model { get; init; }
    public string? Generation { get; init; }
    public int YearFrom { get; init; }
    public int YearTo { get; init; }

    private VehicleName(string make, string model, string? generation, int yearFrom, int yearTo)
    {
        Make = make;
        Model = model;
        Generation = generation;
        YearFrom = yearFrom;
        YearTo = yearTo;
    }

    public static VehicleName Create(string make, string model, int yearFrom, int yearTo, string? generation = null)
    {
        if (string.IsNullOrWhiteSpace(make))
            throw new ArgumentException("Make cannot be empty", nameof(make));

        if (string.IsNullOrWhiteSpace(model))
            throw new ArgumentException("Model cannot be empty", nameof(model));

        if (yearFrom < 1900 || yearFrom > DateTime.UtcNow.Year + 2)
            throw new ArgumentException("Invalid year range", nameof(yearFrom));

        if (yearTo < yearFrom)
            throw new ArgumentException("YearTo cannot be before YearFrom", nameof(yearTo));

        return new VehicleName(
            make.Trim(),
            model.Trim(),
            generation?.Trim(),
            yearFrom,
            yearTo
        );
    }

    public string GetDisplayName()
    {
        var baseName = $"{Make} {Model}";

        if (!string.IsNullOrWhiteSpace(Generation))
            baseName += $" {Generation}";

        baseName += $" {YearFrom}-{YearTo}";

        return baseName;
    }

    public override string ToString() => GetDisplayName();
}
