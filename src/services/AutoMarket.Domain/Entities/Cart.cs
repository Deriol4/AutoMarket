using AutoMarket.Domain.Common;
using AutoMarket.Domain.Enumerations;
using AutoMarket.Domain.ValueObjects;

namespace AutoMarket.Domain.Entities;

public class Cart : Entity<CartId>
{
    public UserId UserId { get; private set; }

    private readonly List<CartItem> _items = new();
    public IReadOnlyCollection<CartItem> Items => _items.AsReadOnly();

    private Cart(CartId id, UserId userId)
        : base(id)
    {
        UserId = userId;
    }

    private Cart() : base()
    {
        UserId = default!;
    }

    public static Cart Create(UserId userId)
    {
        return new Cart(
            CartId.New(),
            userId
        );
    }

    public void AddItem(ProductId productId, int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero", nameof(quantity));

        var existingItem = _items.FirstOrDefault(i => i.ProductId == productId);

        if (existingItem is not null)
        {
            existingItem.IncreaseQuantity(quantity);
        }
        else
        {
            var newItem = CartItem.Create(Id, productId, quantity);
            _items.Add(newItem);
        }

        UpdateTimestamp();
    }

    public void RemoveItem(ProductId productId)
    {
        var item = _items.FirstOrDefault(i => i.ProductId == productId);
        if (item is null)
            throw new InvalidOperationException("Item not found in cart");

        _items.Remove(item);
        UpdateTimestamp();
    }

    public void UpdateQuantity(ProductId productId, int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero. Use RemoveItem to remove items.", nameof(quantity));

        var item = _items.FirstOrDefault(i => i.ProductId == productId);
        if (item is null)
            throw new InvalidOperationException("Item not found in cart");

        item.UpdateQuantity(quantity);
        UpdateTimestamp();
    }

    public void Clear()
    {
        _items.Clear();
        UpdateTimestamp();
    }

    public int GetTotalItems()
    {
        return _items.Sum(i => i.Quantity);
    }

    public bool IsEmpty()
    {
        return !_items.Any();
    }

    public bool HasItem(ProductId productId)
    {
        return _items.Any(i => i.ProductId == productId);
    }

    public Order ConvertToOrder(Address shippingAddress, Address? billingAddress, PaymentMethod paymentMethod, Money shippingCost, Money taxAmount, Dictionary<ProductId, Product> products)
    {
        if (IsEmpty())
            throw new InvalidOperationException("Cannot create order from empty cart");

        var order = Order.Create(UserId, shippingAddress, billingAddress ?? shippingAddress, paymentMethod);

        foreach (var cartItem in _items)
        {
            if (!products.TryGetValue(cartItem.ProductId, out var product))
                throw new InvalidOperationException($"Product {cartItem.ProductId} not found");

            order.AddItem(cartItem.ProductId, cartItem.Quantity, product.Price);
        }

        order.SetShippingCost(shippingCost);
        order.SetTaxAmount(taxAmount);

        return order;
    }
}
