using AutoMarket.Domain.Common;
using AutoMarket.Domain.ValueObjects;

namespace AutoMarket.Domain.Entities;

public class Category : Entity<CategoryId>
{
    public string Name { get; private set; }
    public string? Description { get; private set; }
    public CategoryId? ParentCategoryId { get; private set; }
    public string? ImageUrl { get; private set; }
    public bool IsActive { get; private set; }

    // Navigation property
    private readonly List<Category> _subcategories = new();
    public IReadOnlyCollection<Category> Subcategories => _subcategories.AsReadOnly();

    private Category(CategoryId id, string name, string? description, CategoryId? parentCategoryId, string? imageUrl)
        : base(id)
    {
        Name = name;
        Description = description;
        ParentCategoryId = parentCategoryId;
        ImageUrl = imageUrl;
        IsActive = true;
    }

    private Category() : base()
    {
        Name = default!;
    }

    public static Category Create(string name, string? description = null, CategoryId? parentCategoryId = null, string? imageUrl = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Category name cannot be empty", nameof(name));

        var category = new Category(
            CategoryId.New(),
            name.Trim(),
            description?.Trim(),
            parentCategoryId,
            imageUrl?.Trim()
        );

        return category;
    }

    public void UpdateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Category name cannot be empty", nameof(name));

        Name = name.Trim();
        UpdateTimestamp();
    }

    public void UpdateDescription(string? description)
    {
        Description = description?.Trim();
        UpdateTimestamp();
    }

    public void UpdateImage(string? imageUrl)
    {
        ImageUrl = imageUrl?.Trim();
        UpdateTimestamp();
    }

    public void SetParentCategory(CategoryId? parentCategoryId)
    {
        if (parentCategoryId is not null && parentCategoryId.Equals(Id))
            throw new InvalidOperationException("Category cannot be its own parent");

        ParentCategoryId = parentCategoryId;
        UpdateTimestamp();
    }

    public void RemoveParentCategory()
    {
        ParentCategoryId = null;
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

    public string GetFullPath(IEnumerable<Category> allCategories)
    {
        var path = new List<string> { Name };
        var currentParentId = ParentCategoryId;

        while (currentParentId is not null)
        {
            var parent = allCategories.FirstOrDefault(c => c.Id.Equals(currentParentId));
            if (parent is null) break;

            path.Insert(0, parent.Name);
            currentParentId = parent.ParentCategoryId;
        }

        return string.Join(" > ", path);
    }

    public bool IsSubcategoryOf(CategoryId categoryId, IEnumerable<Category> allCategories)
    {
        var currentParentId = ParentCategoryId;

        while (currentParentId is not null)
        {
            if (currentParentId.Equals(categoryId))
                return true;

            var parent = allCategories.FirstOrDefault(c => c.Id.Equals(currentParentId));
            if (parent is null) break;

            currentParentId = parent.ParentCategoryId;
        }

        return false;
    }
}
