using Orders.Domain.Common;
using Orders.Domain.ValueObjects;
using Orders.Domain.Events;
using Orders.Domain.Exceptions;

namespace Orders.Domain.Entities;

public class Order : AggregateRoot<int>
{
    public CustomerId CustomerId { get; private set; }
    public OrderStatus Status { get; private set; }
    public Money TotalAmount { get; private set; }
    
    private readonly List<OrderItem> _items = new();

    public IEnumerable<OrderItem> Items => _items;

    private Order() : base(0)
    {
        CustomerId = null!;
        TotalAmount = null!;
    }

    public static Order Create(string customerId)
    {
        var order = new Order();
        
        order.CustomerId = CustomerId.Create(customerId) ?? throw new DomainException("Invalid customer ID");
        order.Status = OrderStatus.Pending;
        order.TotalAmount = Money.Zero();

        order.AddDomainEvent(new OrderCreatedEvent(
            order.Id,
            order.CustomerId.Value,
            order.TotalAmount.Amount,
            order.CreatedAt
        ));

        return order;
    }

    public void AddItem(int productId, string productName, int quantity, decimal unitPrice)
    {
        if (Status != OrderStatus.Pending)
            throw new DomainException("Cannot add items to a non-pending order");

        if (quantity <= 0)
            throw new DomainException("Quantity must be greater than 0");

        if (unitPrice <= 0)
            throw new DomainException("Unit price must be greater than 0");

        var existingItem = _items.FirstOrDefault(i => i.ProductId == productId);
        if (existingItem != null)
        {
            existingItem.UpdateQuantity(existingItem.Quantity + quantity);
        }
        else
        {
            var newItem = OrderItem.Create(productId, productName, quantity, unitPrice);
            _items.Add(newItem);
        }

        RecalculateTotal();
        UpdateTimestamp();
    }

    public void RemoveItem(int productId)
    {
        if (Status != OrderStatus.Pending)
            throw new DomainException("Cannot remove items from a non-pending order");

        var item = _items.FirstOrDefault(i => i.ProductId == productId);
        if (item == null)
            throw new DomainException($"Product with ID {productId} not found in order");

        _items.Remove(item);
        RecalculateTotal();
        UpdateTimestamp();
    }

    public void UpdateItemQuantity(int productId, int newQuantity)
    {
        if (Status != OrderStatus.Pending)
            throw new DomainException("Cannot update items in a non-pending order");

        var item = _items.FirstOrDefault(i => i.ProductId == productId);
        if (item == null)
            throw new DomainException($"Product with ID {productId} not found in order");

        if (newQuantity <= 0)
        {
            RemoveItem(productId);
        }
        else
        {
            item.UpdateQuantity(newQuantity);
            RecalculateTotal();
            UpdateTimestamp();
        }
    }

    public void Confirm()
    {
        if (Status != OrderStatus.Pending)
            throw new DomainException("Only pending orders can be confirmed");

        if (!_items.Any())
            throw new DomainException("Cannot confirm an order without items");

        Status = OrderStatus.Confirmed;
        UpdateTimestamp();

        AddDomainEvent(new OrderConfirmedEvent(
            Id,
            CustomerId.Value,
            TotalAmount.Amount,
            UpdatedAt
        ));
    }

    public void Cancel(string reason = "")
    {
        if (Status == OrderStatus.Delivered)
            throw new DomainException("Cannot cancel a delivered order");

        if (Status == OrderStatus.Cancelled)
            throw new DomainException("Order is already cancelled");

        Status = OrderStatus.Cancelled;
        UpdateTimestamp();

        AddDomainEvent(new OrderCancelledEvent(
            Id,
            CustomerId.Value,
            reason,
            UpdatedAt
        ));
    }

    public void Ship()
    {
        if (Status != OrderStatus.Confirmed)
            throw new DomainException("Only confirmed orders can be shipped");

        Status = OrderStatus.Shipped;
        UpdateTimestamp();
    }

    public void Deliver()
    {
        if (Status != OrderStatus.Shipped)
            throw new DomainException("Only shipped orders can be delivered");

        Status = OrderStatus.Delivered;
        UpdateTimestamp();
    }

    private void RecalculateTotal()
    {
        var totalAmount = _items.Sum(i => i.TotalPrice.Amount);
        TotalAmount = Money.Create(totalAmount) ?? throw new DomainException("Invalid total amount calculation");
    }

    public bool CanBeModified()
    {
        return Status == OrderStatus.Pending;
    }

    public bool IsCompleted()
    {
        return Status == OrderStatus.Delivered || Status == OrderStatus.Cancelled;
    }
}

public enum OrderStatus
{
    Pending,
    Confirmed,
    Shipped,
    Delivered,
    Cancelled
}

