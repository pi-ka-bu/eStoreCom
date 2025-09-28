using MediatR;
using Catalog.Application.Queries;
using Catalog.Application.DTOs;
using Catalog.Domain.Repositories;
using Catalog.Domain.ValueObjects;

namespace Catalog.Application.Handlers;

public class GetProductBySkuQueryHandler : IRequestHandler<GetProductBySkuQuery, ProductDto?>
{
    private readonly IProductRepository _productRepository;

    public GetProductBySkuQueryHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository ?? throw new ArgumentNullException(nameof(productRepository));
    }

    public async Task<ProductDto?> Handle(GetProductBySkuQuery request, CancellationToken cancellationToken)
    {
        var sku = Sku.Create(request.Sku);
        if (sku == null)
            return null; // Invalid SKU format
            
        var product = await _productRepository.GetBySkuAsync(sku, cancellationToken);
        
        if (product == null)
            return null;

        return new ProductDto
        {
            Id = product.Id,
            Name = product.Name.Value,
            Description = product.Description,
            Price = product.Price.Amount,
            Currency = product.Price.Currency,
            Sku = product.Sku.Value,
            IsActive = product.IsActive,
            CreatedAt = product.CreatedAt,
            UpdatedAt = product.UpdatedAt
        };
    }
}

