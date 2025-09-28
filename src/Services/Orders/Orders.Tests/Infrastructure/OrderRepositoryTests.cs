using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Xunit;
using Orders.Domain.Entities;
using Orders.Domain.ValueObjects;
using Orders.Infrastructure.Data;
using Orders.Infrastructure.Repositories;

namespace eStoreCom.Orders.Tests.Infrastructure;

public class OrderRepositoryTests : IDisposable
{
    private readonly OrdersDbContext _context;
    private readonly IOrderRepository _repository;

    public OrderRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<OrdersDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new OrdersDbContext(options);
        _repository = new OrderRepository(_context);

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
    public async Task GetAllAsync_ShouldReturnAllOrders()
    {

        var orders = await _repository.GetAllAsync();

        orders.Should().HaveCount(3);
        orders.Should().AllBeOfType<Order>();
    }

    [Fact]
    public async Task GetByIdAsync_WithValidId_ShouldReturnOrder()
    {

        var expectedOrder = await _context.Orders.FirstAsync();

        var order = await _repository.GetByIdAsync(expectedOrder.Id);

        order.Should().NotBeNull();
        order!.Id.Should().Be(expectedOrder.Id);
        order.CustomerId.Value.Should().Be(expectedOrder.CustomerId.Value);
        order.TotalAmount.Amount.Should().Be(expectedOrder.TotalAmount.Amount);
    }

    [Fact]
    public async Task GetByIdAsync_WithInvalidId_ShouldReturnNull()
    {

        var order = await _repository.GetByIdAsync(999);

        order.Should().BeNull();
    }

    [Fact]
    public async Task GetByCustomerIdAsync_WithValidCustomerId_ShouldReturnOrders()
    {

        var orders = await _repository.GetByCustomerIdAsync("CUST-001");

        orders.Should().HaveCount(2); // Two orders for CUST-001
        orders.Should().AllSatisfy(o => o.CustomerId.Value.Should().Be("CUST-001"));
    }

    [Fact]
    public async Task GetByCustomerIdAsync_WithInvalidCustomerId_ShouldReturnEmptyList()
    {

        var orders = await _repository.GetByCustomerIdAsync("INVALID-CUSTOMER");

        orders.Should().BeEmpty();
    }

    [Fact]
    public async Task GetOrdersByStatusAsync_WithPendingStatus_ShouldReturnPendingOrders()
    {

        var orders = await _repository.GetOrdersByStatusAsync(OrderStatus.Pending);

        orders.Should().HaveCount(1); // One pending order
        orders.First().Status.Should().Be(OrderStatus.Pending);
    }

    [Fact]
    public async Task GetOrdersByStatusAsync_WithConfirmedStatus_ShouldReturnConfirmedOrders()
    {

        var orders = await _repository.GetOrdersByStatusAsync(OrderStatus.Confirmed);

        orders.Should().HaveCount(1); // One confirmed order
        orders.First().Status.Should().Be(OrderStatus.Confirmed);
    }

    [Fact]
    public async Task GetStaleOrdersAsync_WithValidCutoffDate_ShouldReturnStaleOrders()
    {

        var cutoffDate = DateTime.UtcNow.AddDays(-30); // 30 days ago

        var staleOrders = await _repository.GetStaleOrdersAsync(cutoffDate);

        staleOrders.Should().HaveCount(3); // All orders are "stale" in our test data
        staleOrders.Should().AllSatisfy(o => o.CreatedAt.Should().BeBefore(cutoffDate));
    }

    [Fact]
    public async Task GetStaleOrdersAsync_WithRecentCutoffDate_ShouldReturnEmptyList()
    {

        var cutoffDate = DateTime.UtcNow.AddMinutes(-1); // 1 minute ago

        var staleOrders = await _repository.GetStaleOrdersAsync(cutoffDate);

        staleOrders.Should().BeEmpty(); // No orders are that recent in our test data
    }

    [Fact]
    public async Task AddAsync_ShouldAddOrderToDatabase()
    {

        var newOrder = Order.Create(
            CustomerId.Create("CUST-003"),
            new[]
            {
                OrderItem.Create(5, "Headphones", 1, Money.Create(199.99m, "USD"))
            }
        );

        var result = await _repository.AddAsync(newOrder);

        result.Should().NotBeNull();
        result.Id.Should().BeGreaterThan(0);

        var savedOrder = await _context.Orders.FindAsync(result.Id);
        savedOrder.Should().NotBeNull();
        savedOrder!.CustomerId.Value.Should().Be("CUST-003");
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateOrderInDatabase()
    {

        var order = await _context.Orders.FirstAsync();
        var originalStatus = order.Status;
        order.Confirm();

        var result = await _repository.UpdateAsync(order);

        result.Should().NotBeNull();
        result.Status.Should().Be(OrderStatus.Confirmed);
        result.Status.Should().NotBe(originalStatus);

        var updatedOrder = await _context.Orders.FindAsync(order.Id);
        updatedOrder!.Status.Should().Be(OrderStatus.Confirmed);
    }

    [Fact]
    public async Task GetOrdersByDateRangeAsync_WithValidRange_ShouldReturnOrdersInRange()
    {

        var startDate = DateTime.UtcNow.AddDays(-7);
        var endDate = DateTime.UtcNow.AddDays(1);

        var orders = await _repository.GetOrdersByDateRangeAsync(startDate, endDate);

        orders.Should().HaveCount(3); // All test orders are within the range
        orders.Should().AllSatisfy(o =>
            o.CreatedAt.Should().BeOnOrAfter(startDate).And.BeOnOrBefore(endDate));
    }

    [Fact]
    public async Task GetOrdersByDateRangeAsync_WithNoOrdersInRange_ShouldReturnEmptyList()
    {

        var startDate = DateTime.UtcNow.AddDays(1); // Future date
        var endDate = DateTime.UtcNow.AddDays(7);

        var orders = await _repository.GetOrdersByDateRangeAsync(startDate, endDate);

        orders.Should().BeEmpty();
    }

    [Fact]
    public async Task GetOrderStatisticsAsync_ShouldReturnCorrectStatistics()
    {

        var statistics = await _repository.GetOrderStatisticsAsync();

        statistics.Should().NotBeNull();
        statistics.TotalOrders.Should().Be(3);
        statistics.PendingOrders.Should().Be(1);
        statistics.ConfirmedOrders.Should().Be(1);
        statistics.ShippedOrders.Should().Be(1);
        statistics.DeliveredOrders.Should().Be(0);
        statistics.CancelledOrders.Should().Be(1);
        statistics.TotalRevenue.Amount.Should().Be(1789.96m); // Sum of all order totals
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}

