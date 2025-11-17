using AutoMarket.Domain.Common;
using AutoMarket.Domain.Enumerations;
using AutoMarket.Domain.ValueObjects;

namespace AutoMarket.Domain.Entities;

public class ProductMedia : Entity<Guid>
{
    public ProductId ProductId { get; private set; }
    public MediaType MediaType { get; private set; }
    public string Url { get; private set; }
    public string? AltText { get; private set; }
    public int DisplayOrder { get; private set; }
    public bool IsPrimary { get; private set; }

    private ProductMedia(Guid id, ProductId productId, MediaType mediaType, string url, string? altText, int displayOrder, bool isPrimary)
        : base(id)
    {
        ProductId = productId;
        MediaType = mediaType;
        Url = url;
        AltText = altText;
        DisplayOrder = displayOrder;
        IsPrimary = isPrimary;
    }

    private ProductMedia() : base()
    {
        ProductId = default!;
        Url = default!;
    }

    public static ProductMedia Create(ProductId productId, MediaType mediaType, string url, string? altText = null, int displayOrder = 0, bool isPrimary = false)
    {
        if (string.IsNullOrWhiteSpace(url))
            throw new ArgumentException("Media URL cannot be empty", nameof(url));

        return new ProductMedia(
            Guid.NewGuid(),
            productId,
            mediaType,
            url.Trim(),
            altText?.Trim(),
            displayOrder,
            isPrimary
        );
    }

    public void UpdateUrl(string url)
    {
        if (string.IsNullOrWhiteSpace(url))
            throw new ArgumentException("Media URL cannot be empty", nameof(url));

        Url = url.Trim();
        UpdateTimestamp();
    }

    public void UpdateAltText(string? altText)
    {
        AltText = altText?.Trim();
        UpdateTimestamp();
    }

    public void UpdateDisplayOrder(int displayOrder)
    {
        DisplayOrder = displayOrder;
        UpdateTimestamp();
    }

    public void SetAsPrimary()
    {
        IsPrimary = true;
        UpdateTimestamp();
    }

    public void UnsetAsPrimary()
    {
        IsPrimary = false;
        UpdateTimestamp();
    }
}
