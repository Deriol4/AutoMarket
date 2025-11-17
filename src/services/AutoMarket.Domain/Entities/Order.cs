using AutoMarket.Domain.Common;
using AutoMarket.Domain.Enumerations;
using AutoMarket.Domain.Exceptions;
using AutoMarket.Domain.ValueObjects;

namespace AutoMarket.Domain.Entities;

public class Order : Entity<OrderId>
{
    public UserId UserId { get; private set; }
    public string OrderNumber { get; private set; }
    public OrderStatus Status { get; private set; }
    public PaymentStatus PaymentStatus { get; private set; }
    public PaymentMethod PaymentMethod { get; private set; }
    public Address ShippingAddress { get; private set; }
    public Address BillingAddress { get; private set; }
    public Money SubTotal { get; private set; }
    public Money ShippingCost { get; private set; }
    public Money TaxAmount { get; private set; }
    public Money Total { get; private set; }
    public DateTime? ShippedAt { get; private set; }
    public DateTime? DeliveredAt { get; private set; }
    public string? TrackingNumber { get; private set; }
    public string? Notes { get; private set; }

    private readonly List<OrderItem> _items = new();
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

    private Order(OrderId id, UserId userId, string orderNumber, Address shippingAddress, Address billingAddress, PaymentMethod paymentMethod)
        : base(id)
    {
        UserId = userId;
        OrderNumber = orderNumber;
        ShippingAddress = shippingAddress;
        BillingAddress = billingAddress;
        PaymentMethod = paymentMethod;
        Status = OrderStatus.Pending;
        PaymentStatus = PaymentStatus.Pending;
        SubTotal = Money.Zero();
        ShippingCost = Money.Zero();
        TaxAmount = Money.Zero();
        Total = Money.Zero();
    }

    private Order() : base()
    {
        UserId = default!;
        OrderNumber = default!;
        ShippingAddress = default!;
        BillingAddress = default!;
        SubTotal = default!;
        ShippingCost = default!;
        TaxAmount = default!;
        Total = default!;
    }

    public static Order Create(UserId userId, Address shippingAddress, Address billingAddress, PaymentMethod paymentMethod)
    {
        var orderNumber = GenerateOrderNumber();

        return new Order(
            OrderId.New(),
            userId,
            orderNumber,
            shippingAddress,
            billingAddress,
            paymentMethod
        );
    }

    private static string GenerateOrderNumber()
    {
        return $"ORD-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}";
    }

    public void AddItem(ProductId productId, int quantity, Money unitPrice)
    {
        if (Status != OrderStatus.Pending)
            throw new InvalidOperationException("Cannot modify order after it has been processed");

        if (quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero", nameof(quantity));

        var existingItem = _items.FirstOrDefault(i => i.ProductId == productId);

        if (existingItem is not null)
        {
            existingItem.UpdateQuantity(existingItem.Quantity + quantity);
        }
        else
        {
            var newItem = OrderItem.Create(Id, productId, quantity, unitPrice);
            _items.Add(newItem);
        }

        RecalculateTotal();
        UpdateTimestamp();
    }

    public void RemoveItem(ProductId productId)
    {
        if (Status != OrderStatus.Pending)
            throw new InvalidOperationException("Cannot modify order after it has been processed");

        var item = _items.FirstOrDefault(i => i.ProductId == productId);
        if (item is null)
            throw new InvalidOperationException("Item not found in order");

        _items.Remove(item);
        RecalculateTotal();
        UpdateTimestamp();
    }

    public void UpdateItemQuantity(ProductId productId, int quantity)
    {
        if (Status != OrderStatus.Pending)
            throw new InvalidOperationException("Cannot modify order after it has been processed");

        if (quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero", nameof(quantity));

        var item = _items.FirstOrDefault(i => i.ProductId == productId);
        if (item is null)
            throw new InvalidOperationException("Item not found in order");

        item.UpdateQuantity(quantity);
        RecalculateTotal();
        UpdateTimestamp();
    }

    public void SetShippingCost(Money shippingCost)
    {
        ShippingCost = shippingCost;
        RecalculateTotal();
        UpdateTimestamp();
    }

    public void SetTaxAmount(Money taxAmount)
    {
        TaxAmount = taxAmount;
        RecalculateTotal();
        UpdateTimestamp();
    }

    private void RecalculateTotal()
    {
        SubTotal = _items.Aggregate(
            Money.Zero(),
            (current, item) => current.Add(item.LineTotal)
        );

        Total = SubTotal.Add(ShippingCost).Add(TaxAmount);
    }

    public Money CalculateTotal()
    {
        return Total;
    }

    public void UpdateShippingAddress(Address shippingAddress)
    {
        if (Status == OrderStatus.Shipped || Status == OrderStatus.Delivered)
            throw new InvalidOperationException("Cannot update shipping address after order has been shipped");

        ShippingAddress = shippingAddress;
        UpdateTimestamp();
    }

    public void UpdateBillingAddress(Address billingAddress)
    {
        if (Status == OrderStatus.Shipped || Status == OrderStatus.Delivered)
            throw new InvalidOperationException("Cannot update billing address after order has been shipped");

        BillingAddress = billingAddress;
        UpdateTimestamp();
    }

    public void MarkAsProcessing()
    {
        if (Status != OrderStatus.Pending)
            throw new InvalidOperationException($"Cannot mark order as processing from {Status} status");

        Status = OrderStatus.Processing;
        UpdateTimestamp();
    }

    public void MarkAsShipped(string trackingNumber)
    {
        if (Status != OrderStatus.Processing)
            throw new InvalidOperationException($"Cannot mark order as shipped from {Status} status");

        if (string.IsNullOrWhiteSpace(trackingNumber))
            throw new ArgumentException("Tracking number is required", nameof(trackingNumber));

        Status = OrderStatus.Shipped;
        ShippedAt = DateTime.UtcNow;
        TrackingNumber = trackingNumber.Trim();
        UpdateTimestamp();
    }

    public void MarkAsDelivered()
    {
        if (Status != OrderStatus.Shipped)
            throw new InvalidOperationException($"Cannot mark order as delivered from {Status} status");

        Status = OrderStatus.Delivered;
        DeliveredAt = DateTime.UtcNow;
        UpdateTimestamp();
    }

    public void Cancel()
    {
        if (!CanBeCancelled())
            throw new OrderCannotBeCancelledException(Status);

        Status = OrderStatus.Cancelled;
        UpdateTimestamp();
    }

    public bool CanBeCancelled()
    {
        return Status == OrderStatus.Pending || Status == OrderStatus.Processing;
    }

    public void MarkPaymentAsPaid()
    {
        PaymentStatus = PaymentStatus.Paid;
        UpdateTimestamp();
    }

    public void MarkPaymentAsFailed()
    {
        PaymentStatus = PaymentStatus.Failed;
        UpdateTimestamp();
    }

    public void MarkPaymentAsRefunded()
    {
        PaymentStatus = PaymentStatus.Refunded;
        UpdateTimestamp();
    }

    public void AddNotes(string notes)
    {
        Notes = string.IsNullOrWhiteSpace(Notes)
            ? notes.Trim()
            : $"{Notes}\n{notes.Trim()}";
        UpdateTimestamp();
    }

    public void UpdateNotes(string? notes)
    {
        Notes = notes?.Trim();
        UpdateTimestamp();
    }

    public int GetTotalItems()
    {
        return _items.Sum(i => i.Quantity);
    }

    public bool HasItems()
    {
        return _items.Any();
    }
}
