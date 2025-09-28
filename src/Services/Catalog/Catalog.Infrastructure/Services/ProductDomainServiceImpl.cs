using Catalog.Domain.Entities;
using Catalog.Domain.ValueObjects;
using Catalog.Domain.Repositories;
using Catalog.Domain.Services;
using Catalog.Domain.Exceptions;

namespace Catalog.Infrastructure.Services;

public class ProductDomainServiceImpl : IProductDomainService
{
    private readonly IProductRepository _productRepository;

    public ProductDomainServiceImpl(IProductRepository productRepository)
    {
        _productRepository = productRepository ?? throw new ArgumentNullException(nameof(productRepository));
    }

    public async Task<bool> IsSkuUniqueAsync(Sku sku, int? excludeProductId = null, CancellationToken cancellationToken = default)
    {
        var existingProduct = await _productRepository.GetBySkuAsync(sku, cancellationToken);
        
        if (existingProduct == null)
            return true;

        return excludeProductId.HasValue && existingProduct.Id == excludeProductId.Value;
    }

    public async Task<bool> CanProductBeDeactivatedAsync(int productId, CancellationToken cancellationToken = default)
    {
        var product = await _productRepository.GetByIdAsync(productId, cancellationToken);
        
        if (product == null)
            throw new DomainException($"Product with ID {productId} not found");


        return product.IsActive;
    }

    public Task<decimal> CalculateDiscountedPriceAsync(Product product, decimal discountPercentage)
    {
        if (product == null)
            throw new ArgumentNullException(nameof(product));

        if (discountPercentage < 0 || discountPercentage > 100)
            throw new DomainException("Discount percentage must be between 0 and 100");

        var discountAmount = product.Price.Amount * (discountPercentage / 100);
        var discountedPrice = product.Price.Amount - discountAmount;

        return Task.FromResult(Math.Max(0, discountedPrice));
    }

    public async Task<bool> IsProductAvailableForPurchaseAsync(int productId, CancellationToken cancellationToken = default)
    {
        var product = await _productRepository.GetByIdAsync(productId, cancellationToken);
        
        if (product == null)
            return false;

        return product.CanBePurchased();
    }
}

