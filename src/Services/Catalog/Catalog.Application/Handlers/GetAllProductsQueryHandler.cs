using MediatR;
using Catalog.Application.Queries;
using Catalog.Application.DTOs;
using Catalog.Domain.Repositories;

namespace Catalog.Application.Handlers;

public class GetAllProductsQueryHandler : IRequestHandler<GetAllProductsQuery, PagedResult<ProductDto>>
{
    private readonly IProductRepository _productRepository;

    public GetAllProductsQueryHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository ?? throw new ArgumentNullException(nameof(productRepository));
    }

    public async Task<PagedResult<ProductDto>> Handle(GetAllProductsQuery request, CancellationToken cancellationToken)
    {


        var allProducts = request.IsActive.HasValue 
            ? await _productRepository.GetActiveProductsAsync(cancellationToken)
            : await _productRepository.GetAllAsync(cancellationToken);

        var productList = allProducts.ToList();

        var skip = (request.Page - 1) * request.PageSize;
        var pagedProducts = productList
            .Skip(skip)
            .Take(request.PageSize)
            .Select(product => new ProductDto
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
            });

        return new PagedResult<ProductDto>
        {
            Items = pagedProducts,
            TotalCount = productList.Count,
            Page = request.Page,
            PageSize = request.PageSize
        };
    }
}

