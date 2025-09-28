using Orders.Domain.Entities;
using Orders.Domain.ValueObjects;

namespace Orders.Domain.Services;

public interface IOrderDomainService
{
    Task<bool> CanOrderBeModifiedAsync(int orderId, CancellationToken cancellationToken = default);
    Task<bool> IsProductAvailableAsync(int productId, CancellationToken cancellationToken = default);
    Task<decimal> GetProductPriceAsync(int productId, CancellationToken cancellationToken = default);
    Task<string> GetProductNameAsync(int productId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Order>> GetStaleOrdersForCancellationAsync(TimeSpan staleThreshold, CancellationToken cancellationToken = default);
    Task<bool> ValidateOrderTotalAsync(Order order, CancellationToken cancellationToken = default);
}

