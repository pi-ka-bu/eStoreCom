using Catalog.Domain.Common;
using Catalog.Domain.ValueObjects;
using Catalog.Domain.Events;
using Catalog.Domain.Exceptions;

namespace Catalog.Domain.Entities;

public class Product : AggregateRoot<int>
{
    public ProductName Name { get; private set; }
    public string Description { get; private set; }
    public Money Price { get; private set; }
    public Sku Sku { get; private set; }
    public Inventory Inventory { get; private set; }
    public bool IsActive { get; private set; }

    private Product() : base(0)
    {
        Name = null!;
        Price = null!;
        Sku = null!;
        Inventory = null!;
    }

    public static Product Create(string name, string? description, decimal price, string sku, int initialQuantity = 0)
    {
        var product = new Product();
        
        product.Name = ProductName.Create(name) ?? throw new DomainException("Invalid product name");
        product.Description = description?.Trim();
        product.Price = Money.Create(price) ?? throw new DomainException("Invalid price");
        product.Sku = Sku.Create(sku) ?? throw new DomainException("Invalid SKU");
        product.Inventory = Inventory.Create(initialQuantity) ?? throw new DomainException("Invalid inventory");
        product.IsActive = true;

        product.AddDomainEvent(new ProductCreatedEvent(
            product.Id,
            product.Name.Value,
            product.Sku.Value,
            product.Price.Amount,
            product.CreatedAt
        ));

        return product;
    }

    public void UpdatePrice(Money newPrice)
    {
        if (newPrice == null)
            throw new ArgumentNullException(nameof(newPrice));

        if (newPrice.Amount <= 0)
            throw new DomainException("Price must be greater than 0");

        if (!IsActive)
            throw new DomainException("Cannot update price of inactive product");

        var oldPrice = Price;
        Price = newPrice;
        UpdateTimestamp();

        AddDomainEvent(new ProductUpdatedEvent(
            Id,
            Name.Value,
            Price.Amount,
            UpdatedAt
        ));
    }

    public void UpdateDetails(string name, string? description)
    {
        if (!IsActive)
            throw new DomainException("Cannot update details of inactive product");

        Name = ProductName.Create(name) ?? throw new DomainException("Invalid product name");
        Description = description?.Trim();
        UpdateTimestamp();

        AddDomainEvent(new ProductUpdatedEvent(
            Id,
            Name.Value,
            Price.Amount,
            UpdatedAt
        ));
    }

    public void Deactivate()
    {
        if (!IsActive)
            throw new DomainException("Product is already inactive");

        IsActive = false;
        UpdateTimestamp();

        AddDomainEvent(new ProductDeactivatedEvent(
            Id,
            Name.Value,
            UpdatedAt
        ));
    }

    public void Activate()
    {
        if (IsActive)
            throw new DomainException("Product is already active");

        IsActive = true;
        UpdateTimestamp();

        AddDomainEvent(new ProductUpdatedEvent(
            Id,
            Name.Value,
            Price.Amount,
            UpdatedAt
        ));
    }

    public void AddStock(int quantity)
    {
        if (!IsActive)
            throw new DomainException("Cannot add stock to inactive product");

        Inventory = Inventory.AddStock(quantity) ?? throw new DomainException("Invalid quantity to add");
        UpdateTimestamp();

        AddDomainEvent(new ProductUpdatedEvent(
            Id,
            Name.Value,
            Price.Amount,
            UpdatedAt
        ));
    }

    public void RemoveStock(int quantity)
    {
        if (!IsActive)
            throw new DomainException("Cannot remove stock from inactive product");

        Inventory = Inventory.RemoveStock(quantity) ?? throw new DomainException("Invalid quantity to remove or insufficient stock");
        UpdateTimestamp();

        AddDomainEvent(new ProductUpdatedEvent(
            Id,
            Name.Value,
            Price.Amount,
            UpdatedAt
        ));
    }

    public void UpdateReorderLevel(int reorderLevel)
    {
        Inventory = Inventory.UpdateReorderLevel(reorderLevel) ?? throw new DomainException("Invalid reorder level");
        UpdateTimestamp();
    }

    public bool CanBePurchased()
    {
        return IsActive && Price.Amount > 0 && Inventory.IsInStock;
    }

    public bool IsAvailable(int requestedQuantity = 1)
    {
        return CanBePurchased() && Inventory.Quantity >= requestedQuantity;
    }
}

