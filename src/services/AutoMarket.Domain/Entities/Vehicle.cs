using AutoMarket.Domain.Common;
using AutoMarket.Domain.ValueObjects;

namespace AutoMarket.Domain.Entities;

public class Vehicle : Entity<VehicleId>
{
    public string Make { get; private set; }
    public string Model { get; private set; }
    public int YearFrom { get; private set; }
    public int YearTo { get; private set; }
    public string? Generation { get; private set; }
    public string? EngineType { get; private set; }
    public string? BodyType { get; private set; }

    private Vehicle(VehicleId id, string make, string model, int yearFrom, int yearTo, string? generation, string? engineType, string? bodyType)
        : base(id)
    {
        Make = make;
        Model = model;
        YearFrom = yearFrom;
        YearTo = yearTo;
        Generation = generation;
        EngineType = engineType;
        BodyType = bodyType;
    }

    private Vehicle() : base()
    {
        Make = default!;
        Model = default!;
    }

    public static Vehicle Create(string make, string model, int yearFrom, int yearTo, string? generation = null, string? engineType = null, string? bodyType = null)
    {
        if (string.IsNullOrWhiteSpace(make))
            throw new ArgumentException("Make cannot be empty", nameof(make));

        if (string.IsNullOrWhiteSpace(model))
            throw new ArgumentException("Model cannot be empty", nameof(model));

        if (yearFrom < 1900 || yearFrom > DateTime.UtcNow.Year + 2)
            throw new ArgumentException("Invalid year range", nameof(yearFrom));

        if (yearTo < yearFrom)
            throw new ArgumentException("YearTo cannot be before YearFrom", nameof(yearTo));

        return new Vehicle(
            VehicleId.New(),
            make.Trim(),
            model.Trim(),
            yearFrom,
            yearTo,
            generation?.Trim(),
            engineType?.Trim(),
            bodyType?.Trim()
        );
    }

    public VehicleName GetVehicleName()
    {
        return VehicleName.Create(Make, Model, YearFrom, YearTo, Generation);
    }

    public string GetDisplayName()
    {
        return GetVehicleName().GetDisplayName();
    }

    public bool IsCompatibleWithYear(int year)
    {
        return year >= YearFrom && year <= YearTo;
    }

    public void UpdateDetails(string make, string model, int yearFrom, int yearTo, string? generation = null)
    {
        if (string.IsNullOrWhiteSpace(make))
            throw new ArgumentException("Make cannot be empty", nameof(make));

        if (string.IsNullOrWhiteSpace(model))
            throw new ArgumentException("Model cannot be empty", nameof(model));

        if (yearFrom < 1900 || yearFrom > DateTime.UtcNow.Year + 2)
            throw new ArgumentException("Invalid year range", nameof(yearFrom));

        if (yearTo < yearFrom)
            throw new ArgumentException("YearTo cannot be before YearFrom", nameof(yearTo));

        Make = make.Trim();
        Model = model.Trim();
        YearFrom = yearFrom;
        YearTo = yearTo;
        Generation = generation?.Trim();
        UpdateTimestamp();
    }

    public void UpdateEngineType(string? engineType)
    {
        EngineType = engineType?.Trim();
        UpdateTimestamp();
    }

    public void UpdateBodyType(string? bodyType)
    {
        BodyType = bodyType?.Trim();
        UpdateTimestamp();
    }
}
