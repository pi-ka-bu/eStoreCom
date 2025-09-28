using Orders.Domain.Entities;
using Orders.Domain.ValueObjects;
using Orders.Domain.Repositories;
using Orders.Domain.Services;
using Orders.Domain.Exceptions;

namespace Orders.Infrastructure.Services;

public class OrderDomainServiceImpl : IOrderDomainService
{
    private readonly IOrderRepository _orderRepository;



    public OrderDomainServiceImpl(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository ?? throw new ArgumentNullException(nameof(orderRepository));
    }

    public async Task<bool> CanOrderBeModifiedAsync(int orderId, CancellationToken cancellationToken = default)
    {
        var order = await _orderRepository.GetByIdAsync(orderId, cancellationToken);
        
        if (order == null)
            throw new DomainException($"Order with ID {orderId} not found");

        return order.CanBeModified();
    }

    public Task<bool> IsProductAvailableAsync(int productId, CancellationToken cancellationToken = default)
    {



        return Task.FromResult(productId > 0);
    }

    public Task<decimal> GetProductPriceAsync(int productId, CancellationToken cancellationToken = default)
    {



        return Task.FromResult(10.00m + (productId % 100)); // Simulate different prices
    }

    public Task<string> GetProductNameAsync(int productId, CancellationToken cancellationToken = default)
    {



        return Task.FromResult($"Product {productId}");
    }

    public async Task<IEnumerable<Order>> GetStaleOrdersForCancellationAsync(TimeSpan staleThreshold, CancellationToken cancellationToken = default)
    {
        var cutoffDate = DateTime.UtcNow.Subtract(staleThreshold);
        var staleOrders = await _orderRepository.GetStaleOrdersAsync(cutoffDate, cancellationToken);

        return staleOrders.Where(o => o.Status == OrderStatus.Pending);
    }

    public Task<bool> ValidateOrderTotalAsync(Order order, CancellationToken cancellationToken = default)
    {
        if (order == null)
            throw new ArgumentNullException(nameof(order));

        var calculatedTotal = order.Items.Sum(item => item.TotalPrice.Amount);
        var orderTotal = order.TotalAmount.Amount;

        return Task.FromResult(Math.Abs(calculatedTotal - orderTotal) < 0.01m); // Allow for small rounding differences
    }
}

