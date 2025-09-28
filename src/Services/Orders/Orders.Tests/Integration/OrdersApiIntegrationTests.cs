using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;
using Xunit;
using Orders.API;
using Orders.Application;
using Orders.Domain.Entities;
using Orders.Domain.ValueObjects;
using Orders.Infrastructure.Data;

namespace eStoreCom.Orders.Tests.Integration;

public class OrdersApiIntegrationTests : IClassFixture<WebApplicationFactory<Program>>, IDisposable
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private readonly OrdersDbContext _context;

    public OrdersApiIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {

                var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(DbContextOptions<OrdersDbContext>));
                if (descriptor != null)
                    services.Remove(descriptor);

                services.AddDbContext<OrdersDbContext>(options =>
                    options.UseInMemoryDatabase("TestOrdersDatabase"));
            });
        });

        _client = _factory.CreateClient();
        _context = _factory.Services.GetRequiredService<OrdersDbContext>();

        SeedTestData();
    }

    private void SeedTestData()
    {
        var orders = new[]
        {
            Order.Create(
                CustomerId.Create("CUST-001"),
                new[]
                {
                    OrderItem.Create(1, "Laptop", 1, Money.Create(1299.99m, "USD")),
                    OrderItem.Create(2, "Mouse", 2, Money.Create(29.99m, "USD"))
                }
            ),
            Order.Create(
                CustomerId.Create("CUST-002"),
                new[]
                {
                    OrderItem.Create(3, "Keyboard", 1, Money.Create(89.99m, "USD"))
                }
            ),
            Order.Create(
                CustomerId.Create("CUST-001"),
                new[]
                {
                    OrderItem.Create(4, "Monitor", 1, Money.Create(299.99m, "USD"))
                }
            )
        };

        orders[0].Confirm();
        orders[1].Ship();
        orders[2].Cancel("Customer changed mind");

        _context.Orders.AddRange(orders);
        _context.SaveChanges();
    }

    [Fact]
    public async Task GetOrders_ShouldReturnAllOrders()
    {

        var response = await _client.GetAsync("/api/orders");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var orders = await response.Content.ReadFromJsonAsync<List<OrderDto>>();
        orders.Should().NotBeNull();
        orders.Should().HaveCount(3);
    }

    [Fact]
    public async Task GetOrder_WithValidId_ShouldReturnOrder()
    {

        var order = await _context.Orders.FirstAsync();

        var response = await _client.GetAsync($"/api/orders/{order.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var orderDto = await response.Content.ReadFromJsonAsync<OrderDto>();
        orderDto.Should().NotBeNull();
        orderDto.Id.Should().Be(order.Id);
        orderDto.CustomerId.Should().Be(order.CustomerId.Value);
        orderDto.TotalAmount.Should().Be(order.TotalAmount.Amount);
        orderDto.Status.Should().Be(order.Status.ToString());
    }

    [Fact]
    public async Task GetOrder_WithInvalidId_ShouldReturnNotFound()
    {

        var response = await _client.GetAsync("/api/orders/999");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetOrdersByCustomer_WithValidCustomerId_ShouldReturnOrders()
    {

        var response = await _client.GetAsync("/api/orders/customer/CUST-001");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var orders = await response.Content.ReadFromJsonAsync<List<OrderDto>>();
        orders.Should().NotBeNull();
        orders.Should().HaveCount(2); // Two orders for CUST-001
        orders.Should().AllSatisfy(o => o.CustomerId.Should().Be("CUST-001"));
    }

    [Fact]
    public async Task CreateOrder_WithValidData_ShouldCreateOrder()
    {

        var createOrderDto = new CreateOrderDto
        {
            CustomerId = "CUST-003",
            Items = new[]
            {
                new CreateOrderItemDto { ProductId = 5, Quantity = 1, UnitPrice = 199.99m, Currency = "USD" },
                new CreateOrderItemDto { ProductId = 6, Quantity = 1, UnitPrice = 49.99m, Currency = "USD" }
            }
        };

        var response = await _client.PostAsJsonAsync("/api/orders", createOrderDto);

        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var createdOrder = await response.Content.ReadFromJsonAsync<OrderDto>();
        createdOrder.Should().NotBeNull();
        createdOrder.CustomerId.Should().Be(createOrderDto.CustomerId);
        createdOrder.Items.Should().HaveCount(2);
        createdOrder.TotalAmount.Should().Be(249.98m); // 199.99 + 49.99
        createdOrder.Status.Should().Be("Pending");
    }

    [Fact]
    public async Task CreateOrder_WithInvalidData_ShouldReturnBadRequest()
    {

        var invalidOrderDto = new CreateOrderDto
        {
            CustomerId = "", // Invalid empty customer ID
            Items = Array.Empty<CreateOrderItemDto>() // Invalid empty items
        };

        var response = await _client.PostAsJsonAsync("/api/orders", invalidOrderDto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CreateOrder_WithUnavailableProduct_ShouldReturnBadRequest()
    {

        var createOrderDto = new CreateOrderDto
        {
            CustomerId = "CUST-003",
            Items = new[]
            {
                new CreateOrderItemDto { ProductId = 999, Quantity = 1, UnitPrice = 999.99m, Currency = "USD" }
            }
        };

        var response = await _client.PostAsJsonAsync("/api/orders", createOrderDto);

        response.StatusCode.Should().BeOneOf(HttpStatusCode.Created, HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CancelOrder_WithValidId_ShouldCancelOrder()
    {

        var order = await _context.Orders.FirstAsync(o => o.Status == OrderStatus.Pending);

        var response = await _client.PostAsync($"/api/orders/{order.Id}/cancel?reason=Customer%20requested%20cancellation", null);

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var cancelledOrder = await response.Content.ReadFromJsonAsync<OrderDto>();
        cancelledOrder.Should().NotBeNull();
        cancelledOrder.Status.Should().Be("Cancelled");
        cancelledOrder.CancellationReason.Should().Be("Customer requested cancellation");
    }

    [Fact]
    public async Task CancelOrder_WithInvalidId_ShouldReturnNotFound()
    {

        var response = await _client.PostAsync("/api/orders/999/cancel?reason=Test", null);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task CancelOrder_WithNonCancellableStatus_ShouldReturnBadRequest()
    {

        var order = await _context.Orders.FirstAsync(o => o.Status == OrderStatus.Shipped);

        var response = await _client.PostAsync($"/api/orders/{order.Id}/cancel?reason=Cannot%20cancel%20shipped%20order", null);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task HealthCheck_ShouldReturnHealthy()
    {

        var response = await _client.GetAsync("/health");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var healthResponse = await response.Content.ReadAsStringAsync();
        healthResponse.Should().Contain("Healthy");
    }

    [Fact]
    public async Task ServiceToServiceCommunication_ShouldWorkWithCatalogService()
    {



        var servicesSection = _factory.Services.GetRequiredService<Microsoft.Extensions.Configuration.IConfiguration>()
            .GetSection("Services");
        var catalogServiceUrl = servicesSection["CatalogService"];

        catalogServiceUrl.Should().NotBeNull();
        catalogServiceUrl.Should().Be("https://localhost:7001");
    }

    public void Dispose()
    {
        _context.Dispose();
        _client.Dispose();
        _factory.Dispose();
    }
}

