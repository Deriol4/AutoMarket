using AutoMarket.Domain.Common;
using AutoMarket.Domain.Exceptions;
using AutoMarket.Domain.ValueObjects;

namespace AutoMarket.Domain.Entities;

public class Product : Entity<ProductId>
{
    public SKU SKU { get; private set; }
    public string Name { get; private set; }
    public string? Description { get; private set; }
    public Money Price { get; private set; }
    public int StockQuantity { get; private set; }
    public CategoryId CategoryId { get; private set; }
    public BrandId BrandId { get; private set; }
    public bool IsActive { get; private set; }
    public bool IsDiscontinued { get; private set; }
    public string? Specifications { get; private set; }
    public decimal? Weight { get; private set; }
    public string? Dimensions { get; private set; }

    // Navigation properties
    private readonly List<ProductMedia> _media = new();
    public IReadOnlyCollection<ProductMedia> Media => _media.AsReadOnly();

    private readonly List<ProductVehicleCompatibility> _compatibilities = new();
    public IReadOnlyCollection<ProductVehicleCompatibility> Compatibilities => _compatibilities.AsReadOnly();

    private Product(ProductId id, SKU sku, string name, string? description, Money price,
        int stockQuantity, CategoryId categoryId, BrandId brandId)
        : base(id)
    {
        SKU = sku;
        Name = name;
        Description = description;
        Price = price;
        StockQuantity = stockQuantity;
        CategoryId = categoryId;
        BrandId = brandId;
        IsActive = true;
        IsDiscontinued = false;
    }

    private Product() : base()
    {
        SKU = default!;
        Name = default!;
        Price = default!;
        CategoryId = default!;
        BrandId = default!;
    }

    public static Product Create(SKU sku, string name, Money price, CategoryId categoryId, BrandId brandId,
        string? description = null, int initialStock = 0)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Product name cannot be empty", nameof(name));

        if (price.Amount <= 0)
            throw new InvalidPriceException();

        if (initialStock < 0)
            throw new InvalidStockException("Stock quantity cannot be negative");

        return new Product(
            ProductId.New(),
            sku,
            name.Trim(),
            description?.Trim(),
            price,
            initialStock,
            categoryId,
            brandId
        );
    }

    public void UpdateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Product name cannot be empty", nameof(name));

        Name = name.Trim();
        UpdateTimestamp();
    }

    public void UpdateDescription(string? description)
    {
        Description = description?.Trim();
        UpdateTimestamp();
    }

    public void UpdatePrice(Money newPrice)
    {
        if (newPrice.Amount <= 0)
            throw new InvalidPriceException();

        Price = newPrice;
        UpdateTimestamp();
    }

    public void UpdateCategory(CategoryId categoryId)
    {
        CategoryId = categoryId;
        UpdateTimestamp();
    }

    public void UpdateBrand(BrandId brandId)
    {
        BrandId = brandId;
        UpdateTimestamp();
    }

    public void UpdateSpecifications(string? specifications)
    {
        Specifications = specifications?.Trim();
        UpdateTimestamp();
    }

    public void UpdateWeight(decimal? weight)
    {
        if (weight.HasValue && weight.Value < 0)
            throw new ArgumentException("Weight cannot be negative", nameof(weight));

        Weight = weight;
        UpdateTimestamp();
    }

    public void UpdateDimensions(string? dimensions)
    {
        Dimensions = dimensions?.Trim();
        UpdateTimestamp();
    }

    public void IncreaseStock(int quantity)
    {
        if (quantity <= 0)
            throw new InvalidStockException("Quantity must be greater than zero");

        StockQuantity += quantity;
        UpdateTimestamp();
    }

    public void DecreaseStock(int quantity)
    {
        if (quantity <= 0)
            throw new InvalidStockException("Quantity must be greater than zero");

        if (StockQuantity < quantity)
            throw new InvalidStockException(quantity, StockQuantity);

        StockQuantity -= quantity;
        UpdateTimestamp();
    }

    public void SetStock(int quantity)
    {
        if (quantity < 0)
            throw new InvalidStockException("Stock quantity cannot be negative");

        StockQuantity = quantity;
        UpdateTimestamp();
    }

    public bool IsInStock()
    {
        return StockQuantity > 0;
    }

    public bool HasSufficientStock(int requestedQuantity)
    {
        return StockQuantity >= requestedQuantity;
    }

    public void Activate()
    {
        if (IsDiscontinued)
            throw new InvalidOperationException("Cannot activate a discontinued product");

        IsActive = true;
        UpdateTimestamp();
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdateTimestamp();
    }

    public void Discontinue()
    {
        IsDiscontinued = true;
        IsActive = false;
        UpdateTimestamp();
    }

    public void AddMedia(ProductMedia media)
    {
        _media.Add(media);
        UpdateTimestamp();
    }

    public void RemoveMedia(ProductMedia media)
    {
        _media.Remove(media);
        UpdateTimestamp();
    }

    public void AddCompatibility(ProductVehicleCompatibility compatibility)
    {
        if (_compatibilities.Any(c => c.VehicleId == compatibility.VehicleId))
            throw new InvalidOperationException("Compatibility for this vehicle already exists");

        _compatibilities.Add(compatibility);
        UpdateTimestamp();
    }

    public void RemoveCompatibility(ProductVehicleCompatibility compatibility)
    {
        _compatibilities.Remove(compatibility);
        UpdateTimestamp();
    }
}
