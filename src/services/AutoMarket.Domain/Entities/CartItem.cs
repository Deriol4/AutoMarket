using AutoMarket.Domain.Common;
using AutoMarket.Domain.ValueObjects;

namespace AutoMarket.Domain.Entities;

public class CartItem : Entity<Guid>
{
    public CartId CartId { get; private set; }
    public ProductId ProductId { get; private set; }
    public int Quantity { get; private set; }

    private CartItem(Guid id, CartId cartId, ProductId productId, int quantity)
        : base(id)
    {
        CartId = cartId;
        ProductId = productId;
        Quantity = quantity;
    }

    private CartItem() : base()
    {
        CartId = default!;
        ProductId = default!;
    }

    public static CartItem Create(CartId cartId, ProductId productId, int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero", nameof(quantity));

        return new CartItem(
            Guid.NewGuid(),
            cartId,
            productId,
            quantity
        );
    }

    public void UpdateQuantity(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero", nameof(quantity));

        Quantity = quantity;
        UpdateTimestamp();
    }

    public void IncreaseQuantity(int amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Amount must be greater than zero", nameof(amount));

        Quantity += amount;
        UpdateTimestamp();
    }

    public void DecreaseQuantity(int amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Amount must be greater than zero", nameof(amount));

        if (Quantity - amount <= 0)
            throw new InvalidOperationException("Quantity would become zero or negative. Remove the item instead.");

        Quantity -= amount;
        UpdateTimestamp();
    }
}
