using AutoMarket.Domain.Common;
using AutoMarket.Domain.ValueObjects;

namespace AutoMarket.Domain.Entities;

public class Brand : Entity<BrandId>
{
    public string Name { get; private set; }
    public string? Description { get; private set; }
    public string? LogoUrl { get; private set; }
    public string? WebsiteUrl { get; private set; }
    public bool IsActive { get; private set; }

    private Brand(BrandId id, string name, string? description, string? logoUrl, string? websiteUrl)
        : base(id)
    {
        Name = name;
        Description = description;
        LogoUrl = logoUrl;
        WebsiteUrl = websiteUrl;
        IsActive = true;
    }

    private Brand() : base()
    {
        Name = default!;
    }

    public static Brand Create(string name, string? description = null, string? logoUrl = null, string? websiteUrl = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Brand name cannot be empty", nameof(name));

        return new Brand(
            BrandId.New(),
            name.Trim(),
            description?.Trim(),
            logoUrl?.Trim(),
            websiteUrl?.Trim()
        );
    }

    public void UpdateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Brand name cannot be empty", nameof(name));

        Name = name.Trim();
        UpdateTimestamp();
    }

    public void UpdateDescription(string? description)
    {
        Description = description?.Trim();
        UpdateTimestamp();
    }

    public void UpdateLogo(string? logoUrl)
    {
        LogoUrl = logoUrl?.Trim();
        UpdateTimestamp();
    }

    public void UpdateWebsite(string? websiteUrl)
    {
        WebsiteUrl = websiteUrl?.Trim();
        UpdateTimestamp();
    }

    public void Activate()
    {
        IsActive = true;
        UpdateTimestamp();
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdateTimestamp();
    }
}
