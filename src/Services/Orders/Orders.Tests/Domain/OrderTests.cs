using FluentAssertions;
using Xunit;
using Orders.Domain.Entities;
using Orders.Domain.ValueObjects;
using Orders.Domain.Exceptions;

namespace eStoreCom.Orders.Tests.Domain;

public class OrderTests
{
    [Fact]
    public void CreateOrder_WithValidData_ShouldSucceed()
    {

        var customerId = CustomerId.Create("CUST-001")!;
        var orderItems = new[]
        {
            OrderItem.Create(1, "Laptop", 1, Money.Create(1299.99m, "USD")),
            OrderItem.Create(2, "Mouse", 2, Money.Create(29.99m, "USD"))
        };

        var order = Order.Create(customerId, orderItems);

        order.Should().NotBeNull();
        order.CustomerId.Should().Be(customerId);
        order.Items.Should().HaveCount(2);
        order.Status.Should().Be(OrderStatus.Pending);
        order.TotalAmount.Amount.Should().Be(1359.97m); // 1299.99 + 59.98
        order.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        order.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void CreateOrder_WithEmptyItems_ShouldThrowException()
    {

        var customerId = CustomerId.Create("CUST-001")!;
        var emptyItems = Array.Empty<OrderItem>();

        Assert.Throws<DomainException>(() => Order.Create(customerId, emptyItems));
    }

    [Fact]
    public void CreateOrder_WithNullItems_ShouldThrowException()
    {

        var customerId = CustomerId.Create("CUST-001")!;

        Assert.Throws<ArgumentNullException>(() => Order.Create(customerId, null!));
    }

    [Fact]
    public void AddItem_WithValidItem_ShouldAddToOrder()
    {

        var order = CreateTestOrder();
        var newItem = OrderItem.Create(3, "Keyboard", 1, Money.Create(89.99m, "USD"));

        order.AddItem(newItem);

        order.Items.Should().HaveCount(3);
        order.TotalAmount.Amount.Should().Be(order.Items.Sum(i => i.TotalPrice.Amount));
    }

    [Fact]
    public void AddItem_WithNullItem_ShouldThrowException()
    {

        var order = CreateTestOrder();

        Assert.Throws<ArgumentNullException>(() => order.AddItem(null!));
    }

    [Fact]
    public void RemoveItem_WithValidItem_ShouldRemoveFromOrder()
    {

        var order = CreateTestOrder();
        var initialCount = order.Items.Count;
        var itemToRemove = order.Items.First();

        order.RemoveItem(itemToRemove);

        order.Items.Should().HaveCount(initialCount - 1);
        order.Items.Should().NotContain(itemToRemove);
        order.TotalAmount.Amount.Should().Be(order.Items.Sum(i => i.TotalPrice.Amount));
    }

    [Fact]
    public void RemoveItem_WithNullItem_ShouldThrowException()
    {

        var order = CreateTestOrder();

        Assert.Throws<ArgumentNullException>(() => order.RemoveItem(null!));
    }

    [Fact]
    public void ConfirmOrder_WithPendingStatus_ShouldChangeToConfirmed()
    {

        var order = CreateTestOrder();

        order.Confirm();

        order.Status.Should().Be(OrderStatus.Confirmed);
        order.ConfirmedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void ConfirmOrder_WithNonPendingStatus_ShouldThrowException()
    {

        var order = CreateTestOrder();
        order.Confirm(); // Already confirmed

        Assert.Throws<DomainException>(() => order.Confirm());
    }

    [Fact]
    public void ShipOrder_WithConfirmedStatus_ShouldChangeToShipped()
    {

        var order = CreateTestOrder();
        order.Confirm();

        order.Ship();

        order.Status.Should().Be(OrderStatus.Shipped);
        order.ShippedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void ShipOrder_WithNonConfirmedStatus_ShouldThrowException()
    {

        var order = CreateTestOrder(); // Still pending

        Assert.Throws<DomainException>(() => order.Ship());
    }

    [Fact]
    public void DeliverOrder_WithShippedStatus_ShouldChangeToDelivered()
    {

        var order = CreateTestOrder();
        order.Confirm();
        order.Ship();

        order.Deliver();

        order.Status.Should().Be(OrderStatus.Delivered);
        order.DeliveredAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void DeliverOrder_WithNonShippedStatus_ShouldThrowException()
    {

        var order = CreateTestOrder();
        order.Confirm(); // Only confirmed, not shipped

        Assert.Throws<DomainException>(() => order.Deliver());
    }

    [Fact]
    public void CancelOrder_WithPendingStatus_ShouldChangeToCancelled()
    {

        var order = CreateTestOrder();

        order.Cancel("Customer requested cancellation");

        order.Status.Should().Be(OrderStatus.Cancelled);
        order.CancelledAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        order.CancellationReason.Should().Be("Customer requested cancellation");
    }

    [Fact]
    public void CancelOrder_WithNonPendingStatus_ShouldThrowException()
    {

        var order = CreateTestOrder();
        order.Confirm(); // Already confirmed

        Assert.Throws<DomainException>(() => order.Cancel("Cannot cancel confirmed order"));
    }

    [Fact]
    public void CanBeModified_WithPendingStatus_ShouldReturnTrue()
    {

        var order = CreateTestOrder();

        var canModify = order.CanBeModified();

        canModify.Should().BeTrue();
    }

    [Fact]
    public void CanBeModified_WithConfirmedStatus_ShouldReturnTrue()
    {

        var order = CreateTestOrder();
        order.Confirm();

        var canModify = order.CanBeModified();

        canModify.Should().BeTrue();
    }

    [Fact]
    public void CanBeModified_WithShippedStatus_ShouldReturnFalse()
    {

        var order = CreateTestOrder();
        order.Confirm();
        order.Ship();

        var canModify = order.CanBeModified();

        canModify.Should().BeFalse();
    }

    [Fact]
    public void OrderItem_Create_WithValidData_ShouldSucceed()
    {

        var productId = 1;
        var productName = "Test Product";
        var quantity = 2;
        var unitPrice = Money.Create(29.99m, "USD");

        var orderItem = OrderItem.Create(productId, productName, quantity, unitPrice);

        orderItem.Should().NotBeNull();
        orderItem.ProductId.Should().Be(productId);
        orderItem.ProductName.Should().Be(productName);
        orderItem.Quantity.Should().Be(quantity);
        orderItem.UnitPrice.Should().Be(unitPrice);
        orderItem.TotalPrice.Amount.Should().Be(59.98m); // 2 * 29.99
    }

    [Fact]
    public void OrderItem_Create_WithZeroQuantity_ShouldThrowException()
    {

        var productId = 1;
        var productName = "Test Product";
        var quantity = 0;
        var unitPrice = Money.Create(29.99m, "USD");

        Assert.Throws<DomainException>(() => OrderItem.Create(productId, productName, quantity, unitPrice));
    }

    [Fact]
    public void OrderItem_Create_WithNegativeQuantity_ShouldThrowException()
    {

        var productId = 1;
        var productName = "Test Product";
        var quantity = -1;
        var unitPrice = Money.Create(29.99m, "USD");

        Assert.Throws<DomainException>(() => OrderItem.Create(productId, productName, quantity, unitPrice));
    }

    [Fact]
    public void CustomerIdValueObject_ShouldValidateFormat()
    {

        var validCustomerId = CustomerId.Create("CUST-001");
        validCustomerId.Should().NotBeNull();
        validCustomerId.Value.Should().Be("CUST-001");

        Assert.Throws<DomainException>(() => CustomerId.Create(""));

        Assert.Throws<DomainException>(() => CustomerId.Create(new string('A', 51)));
    }

    [Fact]
    public void OrderDomainEvents_ShouldBeRaisedOnStateChanges()
    {

        var order = CreateTestOrder();
        var eventsRaised = new List<object>();

        order.DomainEventRaised += (sender, domainEvent) => eventsRaised.Add(domainEvent);

        order.Confirm();

        eventsRaised.Should().HaveCount(1);
        eventsRaised.First().Should().BeOfType<Domain.Events.OrderConfirmedEvent>();
    }

    [Fact]
    public void OrderTotal_ShouldMatchSumOfItemTotals()
    {

        var order = CreateTestOrder();

        var calculatedTotal = order.Items.Sum(item => item.TotalPrice.Amount);
        var orderTotal = order.TotalAmount.Amount;

        calculatedTotal.Should().Be(orderTotal);
        Math.Abs(calculatedTotal - orderTotal).Should().BeLessThan(0.01m); // Allow for small rounding differences
    }

    private static Order CreateTestOrder()
    {
        var customerId = CustomerId.Create("CUST-001")!;
        var orderItems = new[]
        {
            OrderItem.Create(1, "Laptop", 1, Money.Create(1299.99m, "USD")),
            OrderItem.Create(2, "Mouse", 2, Money.Create(29.99m, "USD"))
        };

        return Order.Create(customerId, orderItems);
    }
}

