using AutoMarket.Domain.Common;
using AutoMarket.Domain.Enumerations;
using AutoMarket.Domain.ValueObjects;

namespace AutoMarket.Domain.Entities;

public class ProductVehicleCompatibility : Entity<Guid>
{
    public ProductId ProductId { get; private set; }
    public VehicleId VehicleId { get; private set; }
    public CompatibilityLevel CompatibilityLevel { get; private set; }
    public string? Notes { get; private set; }

    private ProductVehicleCompatibility(Guid id, ProductId productId, VehicleId vehicleId, CompatibilityLevel compatibilityLevel, string? notes)
        : base(id)
    {
        ProductId = productId;
        VehicleId = vehicleId;
        CompatibilityLevel = compatibilityLevel;
        Notes = notes;
    }

    private ProductVehicleCompatibility() : base()
    {
        ProductId = default!;
        VehicleId = default!;
    }

    public static ProductVehicleCompatibility Create(ProductId productId, VehicleId vehicleId, CompatibilityLevel compatibilityLevel, string? notes = null)
    {
        return new ProductVehicleCompatibility(
            Guid.NewGuid(),
            productId,
            vehicleId,
            compatibilityLevel,
            notes?.Trim()
        );
    }

    public void UpdateCompatibilityLevel(CompatibilityLevel compatibilityLevel)
    {
        CompatibilityLevel = compatibilityLevel;
        UpdateTimestamp();
    }

    public void UpdateNotes(string? notes)
    {
        Notes = notes?.Trim();
        UpdateTimestamp();
    }
}
