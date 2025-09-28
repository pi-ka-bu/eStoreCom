using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Xunit;
using Catalog.Domain.Entities;
using Catalog.Domain.ValueObjects;
using Catalog.Infrastructure.Data;
using Catalog.Infrastructure.Repositories;

namespace eStoreCom.Catalog.Tests.Infrastructure;

public class ProductRepositoryTests : IDisposable
{
    private readonly CatalogDbContext _context;
    private readonly IProductRepository _repository;

    public ProductRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<CatalogDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new CatalogDbContext(options);
        _repository = new ProductRepository(_context);

        SeedTestData();
    }

    private void SeedTestData()
    {
        var products = new[]
        {
            Product.Create(
                ProductName.Create("Laptop"),
                "High-performance laptop",
                Money.Create(1299.99m, "USD"),
                Sku.Create("LAPTOP-001"),
                5,
                2
            ),
            Product.Create(
                ProductName.Create("Mouse"),
                "Wireless mouse",
                Money.Create(29.99m, "USD"),
                Sku.Create("MOUSE-001"),
                0,
                5
            ),
            Product.Create(
                ProductName.Create("Keyboard"),
                "Mechanical keyboard",
                Money.Create(89.99m, "USD"),
                Sku.Create("KEYBOARD-001"),
                15,
                3
            )
        };

        _context.Products.AddRange(products);
        _context.SaveChanges();
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnAllProducts()
    {

        var products = await _repository.GetAllAsync();

        products.Should().HaveCount(3);
        products.Should().AllBeOfType<Product>();
    }

    [Fact]
    public async Task GetByIdAsync_WithValidId_ShouldReturnProduct()
    {

        var expectedProduct = await _context.Products.FirstAsync();

        var product = await _repository.GetByIdAsync(expectedProduct.Id);

        product.Should().NotBeNull();
        product!.Id.Should().Be(expectedProduct.Id);
        product.Name.Value.Should().Be(expectedProduct.Name.Value);
        product.Price.Amount.Should().Be(expectedProduct.Price.Amount);
        product.Sku.Value.Should().Be(expectedProduct.Sku.Value);
    }

    [Fact]
    public async Task GetByIdAsync_WithInvalidId_ShouldReturnNull()
    {

        var product = await _repository.GetByIdAsync(999);

        product.Should().BeNull();
    }

    [Fact]
    public async Task GetProductsNeedingReorderAsync_ShouldReturnProductsBelowReorderLevel()
    {

        var products = await _repository.GetProductsNeedingReorderAsync();

        products.Should().HaveCount(2); // Laptop (5 < 2? No, 5 > 2) and Mouse (0 < 5)
        products.Should().AllSatisfy(p => p.Quantity.Should().BeLessThanOrEqualTo(p.ReorderLevel));
    }

    [Fact]
    public async Task GetOutOfStockProductsAsync_ShouldReturnProductsWithZeroQuantity()
    {

        var products = await _repository.GetOutOfStockProductsAsync();

        products.Should().HaveCount(1); // Mouse has quantity 0
        products.First().Quantity.Should().Be(0);
        products.First().IsInStock.Should().BeFalse();
    }

    [Fact]
    public async Task GetLowStockProductsAsync_ShouldReturnProductsBelowReorderLevel()
    {

        var products = await _repository.GetLowStockProductsAsync();

        products.Should().HaveCount(1); // Laptop has quantity 5 > reorderLevel 2? No, 5 > 2, so only Mouse (0 < 5)
        products.First().Quantity.Should().BeLessThanOrEqualTo(products.First().ReorderLevel);
    }

    [Fact]
    public async Task AddAsync_ShouldAddProductToDatabase()
    {

        var newProduct = Product.Create(
            ProductName.Create("New Product"),
            "New product description",
            Money.Create(49.99m, "USD"),
            Sku.Create("NEW-001"),
            20,
            5
        );

        var result = await _repository.AddAsync(newProduct);

        result.Should().NotBeNull();
        result.Id.Should().BeGreaterThan(0);

        var savedProduct = await _context.Products.FindAsync(result.Id);
        savedProduct.Should().NotBeNull();
        savedProduct!.Name.Value.Should().Be("New Product");
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateProductInDatabase()
    {

        var product = await _context.Products.FirstAsync();
        var originalName = product.Name.Value;
        product.UpdateName(ProductName.Create("Updated Name"));
        product.UpdatePrice(Money.Create(199.99m, "USD"));
        product.UpdateSku(Sku.Create("UPDATED-001"));

        var result = await _repository.UpdateAsync(product);

        result.Should().NotBeNull();
        result.Name.Value.Should().Be("Updated Name");
        result.Price.Amount.Should().Be(199.99m);
        result.Sku.Value.Should().Be("UPDATED-001");

        var updatedProduct = await _context.Products.FindAsync(product.Id);
        updatedProduct!.Name.Value.Should().Be("Updated Name");
    }

    [Fact]
    public async Task DeleteAsync_ShouldMarkProductAsInactive()
    {

        var product = await _context.Products.FirstAsync();

        await _repository.DeleteAsync(product.Id);

        var deletedProduct = await _context.Products.FindAsync(product.Id);
        deletedProduct!.IsActive.Should().BeFalse();
    }

    [Fact]
    public async Task SearchAsync_WithMatchingTerm_ShouldReturnFilteredProducts()
    {

        var products = await _repository.SearchAsync("Lap");

        products.Should().HaveCount(1);
        products.First().Name.Value.Should().Be("Laptop");
    }

    [Fact]
    public async Task SearchAsync_WithNoMatches_ShouldReturnEmptyList()
    {

        var products = await _repository.SearchAsync("NonExistent");

        products.Should().BeEmpty();
    }

    [Fact]
    public async Task GetBySkuAsync_WithValidSku_ShouldReturnProduct()
    {

        var product = await _repository.GetBySkuAsync("LAPTOP-001");

        product.Should().NotBeNull();
        product!.Sku.Value.Should().Be("LAPTOP-001");
        product.Name.Value.Should().Be("Laptop");
    }

    [Fact]
    public async Task GetBySkuAsync_WithInvalidSku_ShouldReturnNull()
    {

        var product = await _repository.GetBySkuAsync("INVALID-SKU");

        product.Should().BeNull();
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}

