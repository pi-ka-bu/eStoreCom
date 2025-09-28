using Catalog.Domain.Entities;
using Catalog.Domain.ValueObjects;

namespace Catalog.Domain.Services;

public interface IProductDomainService
{
    Task<bool> IsSkuUniqueAsync(Sku sku, int? excludeProductId = null, CancellationToken cancellationToken = default);
    Task<bool> CanProductBeDeactivatedAsync(int productId, CancellationToken cancellationToken = default);
    Task<decimal> CalculateDiscountedPriceAsync(Product product, decimal discountPercentage);
    Task<bool> IsProductAvailableForPurchaseAsync(int productId, CancellationToken cancellationToken = default);
}

