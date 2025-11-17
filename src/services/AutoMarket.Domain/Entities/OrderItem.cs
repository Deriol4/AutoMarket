using AutoMarket.Domain.Common;
using AutoMarket.Domain.ValueObjects;

namespace AutoMarket.Domain.Entities;

public class OrderItem : Entity<Guid>
{
    public OrderId OrderId { get; private set; }
    public ProductId ProductId { get; private set; }
    public int Quantity { get; private set; }
    public Money UnitPrice { get; private set; }  // Price snapshot at time of order
    public Money LineTotal { get; private set; }

    private OrderItem(Guid id, OrderId orderId, ProductId productId, int quantity, Money unitPrice)
        : base(id)
    {
        OrderId = orderId;
        ProductId = productId;
        Quantity = quantity;
        UnitPrice = unitPrice;
        LineTotal = unitPrice.Multiply(quantity);
    }

    private OrderItem() : base()
    {
        OrderId = default!;
        ProductId = default!;
        UnitPrice = default!;
        LineTotal = default!;
    }

    public static OrderItem Create(OrderId orderId, ProductId productId, int quantity, Money unitPrice)
    {
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero", nameof(quantity));

        if (unitPrice.Amount <= 0)
            throw new ArgumentException("Unit price must be greater than zero", nameof(unitPrice));

        return new OrderItem(
            Guid.NewGuid(),
            orderId,
            productId,
            quantity,
            unitPrice
        );
    }

    public void UpdateQuantity(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero", nameof(quantity));

        Quantity = quantity;
        LineTotal = UnitPrice.Multiply(quantity);
        UpdateTimestamp();
    }
}
