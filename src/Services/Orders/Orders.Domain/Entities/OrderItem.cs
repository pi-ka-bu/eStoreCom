using Orders.Domain.Common;
using Orders.Domain.ValueObjects;
using Orders.Domain.Exceptions;

namespace Orders.Domain.Entities;

public class OrderItem : Entity<int>
{
    public int OrderId { get; private set; }
    public Order Order { get; private set; } = null!;
    
    public int ProductId { get; private set; }
    public string ProductName { get; private set; }
    public int Quantity { get; private set; }
    public Money UnitPrice { get; private set; }
    public Money TotalPrice { get; private set; }

    private OrderItem() : base(0)
    {
        ProductName = string.Empty;
        UnitPrice = null!;
        TotalPrice = null!;
    }

    public static OrderItem Create(int productId, string productName, int quantity, decimal unitPrice)
    {
        if (productId <= 0)
            throw new ArgumentException("Product ID must be greater than 0", nameof(productId));

        if (string.IsNullOrWhiteSpace(productName))
            throw new ArgumentException("Product name cannot be null or empty", nameof(productName));

        if (quantity <= 0)
            throw new ArgumentException("Quantity must be greater than 0", nameof(quantity));

        if (unitPrice <= 0)
            throw new ArgumentException("Unit price must be greater than 0", nameof(unitPrice));

        var orderItem = new OrderItem();
        orderItem.ProductId = productId;
        orderItem.ProductName = productName.Trim();
        orderItem.Quantity = quantity;
        orderItem.UnitPrice = Money.Create(unitPrice) ?? throw new DomainException("Invalid unit price");
        orderItem.CalculateTotalPrice();

        return orderItem;
    }

    public void UpdateQuantity(int newQuantity)
    {
        if (newQuantity <= 0)
            throw new DomainException("Quantity must be greater than 0");
        
        Quantity = newQuantity;
        CalculateTotalPrice();
        UpdateTimestamp();
    }

    public void UpdateUnitPrice(decimal newUnitPrice)
    {
        if (newUnitPrice <= 0)
            throw new DomainException("Unit price must be greater than 0");
        
        UnitPrice = Money.Create(newUnitPrice) ?? throw new DomainException("Invalid unit price");
        CalculateTotalPrice();
        UpdateTimestamp();
    }

    private void CalculateTotalPrice()
    {
        TotalPrice = UnitPrice.Multiply(Quantity);
    }

    public decimal GetLineTotal()
    {
        return TotalPrice.Amount;
    }
}

