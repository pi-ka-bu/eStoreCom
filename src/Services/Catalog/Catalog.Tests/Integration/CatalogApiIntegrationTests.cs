using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;
using Xunit;
using Catalog.API;
using Catalog.Application;
using Catalog.Domain.Entities;
using Catalog.Domain.ValueObjects;
using Catalog.Infrastructure.Data;

namespace eStoreCom.Catalog.Tests.Integration;

public class CatalogApiIntegrationTests : IClassFixture<WebApplicationFactory<Program>>, IDisposable
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private readonly CatalogDbContext _context;

    public CatalogApiIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {

                var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(DbContextOptions<CatalogDbContext>));
                if (descriptor != null)
                    services.Remove(descriptor);

                services.AddDbContext<CatalogDbContext>(options =>
                    options.UseInMemoryDatabase("TestDatabase"));
            });
        });

        _client = _factory.CreateClient();
        _context = _factory.Services.GetRequiredService<CatalogDbContext>();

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
    public async Task GetProducts_ShouldReturnAllProducts()
    {

        var response = await _client.GetAsync("/Products");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var products = await response.Content.ReadFromJsonAsync<List<ProductDto>>();
        products.Should().NotBeNull();
        products.Should().HaveCount(3);
    }

    [Fact]
    public async Task GetProduct_WithValidId_ShouldReturnProduct()
    {

        var product = await _context.Products.FirstAsync();

        var response = await _client.GetAsync($"/Products/{product.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var productDto = await response.Content.ReadFromJsonAsync<ProductDto>();
        productDto.Should().NotBeNull();
        productDto.Id.Should().Be(product.Id);
        productDto.Name.Should().Be(product.Name.Value);
        productDto.Price.Should().Be(product.Price.Amount);
        productDto.Sku.Should().Be(product.Sku.Value);
    }

    [Fact]
    public async Task GetProduct_WithInvalidId_ShouldReturnNotFound()
    {

        var response = await _client.GetAsync("/Products/999");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task CreateProduct_WithValidData_ShouldCreateProduct()
    {

        var createProductDto = new CreateProductDto
        {
            Name = "New Test Product",
            Description = "A new test product",
            Price = 49.99m,
            Currency = "USD",
            Sku = "NEW-TEST-001",
            InitialQuantity = 10,
            ReorderLevel = 3
        };

        var response = await _client.PostAsJsonAsync("/Products", createProductDto);

        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var createdProduct = await response.Content.ReadFromJsonAsync<ProductDto>();
        createdProduct.Should().NotBeNull();
        createdProduct.Name.Should().Be(createProductDto.Name);
        createdProduct.Price.Should().Be(createProductDto.Price);
        createdProduct.Sku.Should().Be(createProductDto.Sku);
        createdProduct.Quantity.Should().Be(createProductDto.InitialQuantity);
        createdProduct.ReorderLevel.Should().Be(createProductDto.ReorderLevel);
    }

    [Fact]
    public async Task CreateProduct_WithInvalidData_ShouldReturnBadRequest()
    {

        var invalidProductDto = new CreateProductDto
        {
            Name = "", // Invalid empty name
            Price = -10m, // Invalid negative price
            Sku = "INVALID"
        };

        var response = await _client.PostAsJsonAsync("/Products", invalidProductDto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task UpdateProduct_WithValidData_ShouldUpdateProduct()
    {

        var product = await _context.Products.FirstAsync();
        var updateProductDto = new UpdateProductDto
        {
            Name = "Updated Product Name",
            Description = "Updated description",
            Price = 149.99m,
            Sku = "UPDATED-001",
            IsActive = false
        };

        var response = await _client.PutAsJsonAsync($"/Products/{product.Id}", updateProductDto);

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var updatedProduct = await response.Content.ReadFromJsonAsync<ProductDto>();
        updatedProduct.Should().NotBeNull();
        updatedProduct.Name.Should().Be(updateProductDto.Name);
        updatedProduct.Description.Should().Be(updateProductDto.Description);
        updatedProduct.Price.Should().Be(updateProductDto.Price);
        updatedProduct.Sku.Should().Be(updateProductDto.Sku);
        updatedProduct.IsActive.Should().Be(updateProductDto.IsActive);
    }

    [Fact]
    public async Task UpdateProduct_WithInvalidId_ShouldReturnNotFound()
    {

        var updateProductDto = new UpdateProductDto
        {
            Name = "Updated Product",
            Price = 99.99m,
            Sku = "UPDATED-001",
            IsActive = true
        };

        var response = await _client.PutAsJsonAsync("/Products/999", updateProductDto);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task DeleteProduct_WithValidId_ShouldDeactivateProduct()
    {

        var product = await _context.Products.FirstAsync();

        var response = await _client.DeleteAsync($"/Products/{product.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var deactivatedProduct = await _context.Products.FindAsync(product.Id);
        deactivatedProduct!.IsActive.Should().BeFalse();
    }

    [Fact]
    public async Task AddStock_WithValidData_ShouldIncreaseQuantity()
    {

        var product = await _context.Products.FirstAsync();
        var initialQuantity = product.Quantity;
        var addStockDto = new AddStockDto
        {
            Quantity = 5,
            Reason = "Test stock addition"
        };

        var response = await _client.PostAsJsonAsync($"/Products/{product.Id}/stock/add", addStockDto);

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var updatedProduct = await response.Content.ReadFromJsonAsync<ProductDto>();
        updatedProduct.Should().NotBeNull();
        updatedProduct.Quantity.Should().Be(initialQuantity + addStockDto.Quantity);
    }

    [Fact]
    public async Task RemoveStock_WithValidData_ShouldDecreaseQuantity()
    {

        var product = await _context.Products.FirstAsync(p => p.Quantity > 0);
        var initialQuantity = product.Quantity;
        var removeStockDto = new RemoveStockDto
        {
            Quantity = 2,
            Reason = "Test stock removal"
        };

        var response = await _client.PostAsJsonAsync($"/Products/{product.Id}/stock/remove", removeStockDto);

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var updatedProduct = await response.Content.ReadFromJsonAsync<ProductDto>();
        updatedProduct.Should().NotBeNull();
        updatedProduct.Quantity.Should().Be(initialQuantity - removeStockDto.Quantity);
    }

    [Fact]
    public async Task GetProductsNeedingReorder_ShouldReturnProductsBelowReorderLevel()
    {

        var response = await _client.GetAsync("/Products/reorder");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var products = await response.Content.ReadFromJsonAsync<List<ProductDto>>();
        products.Should().NotBeNull();
        products.Should().HaveCount(2); // Laptop (5 > 2? No) and Mouse (0 < 5)
        products.Should().AllSatisfy(p => p.Quantity.Should().BeLessThanOrEqualTo(p.ReorderLevel));
    }

    [Fact]
    public async Task SearchProducts_WithMatchingTerm_ShouldReturnFilteredProducts()
    {

        var response = await _client.GetAsync("/Products/search?searchTerm=Lap");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var products = await response.Content.ReadFromJsonAsync<List<ProductDto>>();
        products.Should().NotBeNull();
        products.Should().HaveCount(1);
        products.First().Name.Should().Contain("Lap");
    }

    [Fact]
    public async Task HealthCheck_ShouldReturnHealthy()
    {

        var response = await _client.GetAsync("/health");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var healthResponse = await response.Content.ReadAsStringAsync();
        healthResponse.Should().Contain("Healthy");
    }

    public void Dispose()
    {
        _context.Dispose();
        _client.Dispose();
        _factory.Dispose();
    }
}

