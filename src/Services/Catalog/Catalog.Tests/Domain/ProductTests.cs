using FluentAssertions;
using Xunit;
using Catalog.Domain.Entities;
using Catalog.Domain.ValueObjects;
using Catalog.Domain.Exceptions;

namespace eStoreCom.Catalog.Tests.Domain;

public class ProductTests
{
    [Fact]
    public void CreateProduct_WithValidData_ShouldSucceed()
    {

        var name = ProductName.Create("Test Product")!; // Using ! since we know it's valid
        var description = "Test Description";
        var price = Money.Create(99.99m, "USD");
        var sku = Sku.Create("TEST-001")!;
        var quantity = 10;
        var reorderLevel = 5;

        var product = Product.Create(name, description, price, sku, quantity, reorderLevel);

        product.Should().NotBeNull();
        product.Name.Should().Be(name);
        product.Description.Should().Be(description);
        product.Price.Should().Be(price);
        product.Sku.Should().Be(sku);
        product.Quantity.Should().Be(quantity);
        product.ReorderLevel.Should().Be(reorderLevel);
        product.IsActive.Should().BeTrue();
        product.IsInStock.Should().BeTrue();
        product.NeedsReorder.Should().BeFalse(); // quantity > reorderLevel
    }

    [Fact]
    public void CreateProduct_WithInsufficientQuantity_ShouldSetNeedsReorderToTrue()
    {

        var name = ProductName.Create("Test Product")!;
        var price = Money.Create(99.99m, "USD");
        var sku = Sku.Create("TEST-001")!;
        var quantity = 3; // Less than reorder level
        var reorderLevel = 5;

        var product = Product.Create(name, "Test Description", price, sku, quantity, reorderLevel);

        product.NeedsReorder.Should().BeTrue();
        product.IsInStock.Should().BeTrue(); // quantity > 0
    }

    [Fact]
    public void CreateProduct_WithZeroQuantity_ShouldSetIsInStockToFalse()
    {

        var name = ProductName.Create("Test Product")!;
        var price = Money.Create(99.99m, "USD");
        var sku = Sku.Create("TEST-001")!;
        var quantity = 0;
        var reorderLevel = 5;

        var product = Product.Create(name, "Test Description", price, sku, quantity, reorderLevel);

        product.IsInStock.Should().BeFalse();
        product.Quantity.Should().Be(0);
    }

    [Fact]
    public void AddStock_WithValidQuantity_ShouldIncreaseQuantity()
    {

        var product = CreateTestProduct();
        var initialQuantity = product.Quantity;
        var stockToAdd = 5;

        product.AddStock(stockToAdd, "Test stock addition");

        product.Quantity.Should().Be(initialQuantity + stockToAdd);
        product.IsInStock.Should().BeTrue();
    }

    [Fact]
    public void AddStock_WithNegativeQuantity_ShouldThrowException()
    {

        var product = CreateTestProduct();

        Assert.Throws<DomainException>(() => product.AddStock(-1, "Invalid stock addition"));
    }

    [Fact]
    public void RemoveStock_WithValidQuantity_ShouldDecreaseQuantity()
    {

        var product = CreateTestProduct();
        var initialQuantity = product.Quantity;
        var stockToRemove = 3;

        product.RemoveStock(stockToRemove, "Test stock removal");

        product.Quantity.Should().Be(initialQuantity - stockToRemove);
    }

    [Fact]
    public void RemoveStock_WithInsufficientQuantity_ShouldThrowException()
    {

        var product = CreateTestProduct();
        var stockToRemove = product.Quantity + 1;

        Assert.Throws<DomainException>(() => product.RemoveStock(stockToRemove, "Insufficient stock"));
    }

    [Fact]
    public void UpdateReorderLevel_WithValidLevel_ShouldUpdateLevel()
    {

        var product = CreateTestProduct();
        var newReorderLevel = 10;

        product.UpdateReorderLevel(newReorderLevel);

        product.ReorderLevel.Should().Be(newReorderLevel);
        product.NeedsReorder.Should().Be(product.Quantity <= newReorderLevel);
    }

    [Fact]
    public void DeactivateProduct_ShouldSetIsActiveToFalse()
    {

        var product = CreateTestProduct();

        product.Deactivate();

        product.IsActive.Should().BeFalse();
    }

    [Fact]
    public void ActivateProduct_ShouldSetIsActiveToTrue()
    {

        var product = CreateTestProduct();
        product.Deactivate();

        product.Activate();

        product.IsActive.Should().BeTrue();
    }

    [Fact]
    public void MoneyValueObject_ShouldSupportArithmeticOperations()
    {

        var price1 = Money.Create(10.00m, "USD");
        var price2 = Money.Create(15.00m, "USD");
        var price3 = Money.Create(5.00m, "USD");

        var sum = price1 + price2;
        var difference = price2 - price1;
        var product = price1 * 3;
        var quotient = price2 / price1;

        sum.Amount.Should().Be(25.00m);
        difference.Amount.Should().Be(5.00m);
        product.Amount.Should().Be(30.00m);
        quotient.Amount.Should().Be(1.5m);

        (price1 == price3).Should().BeFalse();
        (price1 != price3).Should().BeTrue();
    }

    [Fact]
    public void ProductNameValueObject_ShouldValidateConstraints()
    {

        var validName = ProductName.Create("Valid Product Name");
        validName.Should().NotBeNull();
        validName.Value.Should().Be("Valid Product Name");

        Assert.Throws<DomainException>(() => ProductName.Create(""));

        Assert.Throws<DomainException>(() => ProductName.Create(new string('A', 101)));
    }

    [Fact]
    public void SkuValueObject_ShouldValidateFormat()
    {

        var validSku = Sku.Create("PROD-001");
        validSku.Should().NotBeNull();
        validSku.Value.Should().Be("PROD-001");

        Assert.Throws<DomainException>(() => Sku.Create(""));

        Assert.Throws<DomainException>(() => Sku.Create(new string('A', 51)));
    }

    [Fact]
    public void ProductDomainEvents_ShouldBeRaisedOnStateChanges()
    {

        var product = CreateTestProduct();
        var eventsRaised = new List<object>();

        product.DomainEventRaised += (sender, domainEvent) => eventsRaised.Add(domainEvent);

        product.AddStock(5, "Test stock addition");

        eventsRaised.Should().HaveCount(1);
        eventsRaised.First().Should().BeOfType<Catalog.Domain.Events.ProductUpdatedEvent>();
    }

    private static Product CreateTestProduct()
    {
        var name = ProductName.Create("Test Product")!;
        var price = Money.Create(99.99m, "USD");
        var sku = Sku.Create("TEST-001")!;
        return Product.Create(name, "Test Description", price, sku, 10, 5);
    }
}

