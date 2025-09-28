using MediatR;
using Catalog.Application.Queries;
using Catalog.Application.DTOs;
using Catalog.Domain.Repositories;

namespace Catalog.Application.Handlers;



public class GetProductsNeedingReorderQueryHandler : IRequestHandler<GetProductsNeedingReorderQuery, IEnumerable<ProductDto>>
{
    private readonly IProductRepository _productRepository;

    public GetProductsNeedingReorderQueryHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository ?? throw new ArgumentNullException(nameof(productRepository));
    }

    public async Task<IEnumerable<ProductDto>> Handle(GetProductsNeedingReorderQuery request, CancellationToken cancellationToken)
    {
        var products = await _productRepository.GetAllAsync(cancellationToken);

        var productsNeedingReorder = products
            .Where(p => p.IsActive && p.Inventory.NeedsReorder)
            .Select(product => new ProductDto
            {
                Id = product.Id,
                Name = product.Name.Value,
                Description = product.Description,
                Price = product.Price.Amount,
                Currency = product.Price.Currency,
                Sku = product.Sku.Value,
                IsActive = product.IsActive,
                Quantity = product.Inventory.Quantity,
                ReorderLevel = product.Inventory.ReorderLevel,
                IsInStock = product.Inventory.IsInStock,
                NeedsReorder = product.Inventory.NeedsReorder,
                CreatedAt = product.CreatedAt,
                UpdatedAt = product.UpdatedAt
            });

        return productsNeedingReorder;
    }
}

