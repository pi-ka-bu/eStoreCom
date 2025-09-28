using MediatR;
using Catalog.Application.Queries;
using Catalog.Application.DTOs;
using Catalog.Domain.Repositories;

namespace Catalog.Application.Handlers;

public class SearchProductsQueryHandler : IRequestHandler<SearchProductsQuery, PagedResult<ProductDto>>
{
    private readonly IProductRepository _productRepository;

    public SearchProductsQueryHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository ?? throw new ArgumentNullException(nameof(productRepository));
    }

    public async Task<PagedResult<ProductDto>> Handle(SearchProductsQuery request, CancellationToken cancellationToken)
    {

        var products = new List<Catalog.Domain.Entities.Product>();

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var searchResults = await _productRepository.SearchByNameAsync(request.SearchTerm, cancellationToken);
            products.AddRange(searchResults);
        }
        else
        {
            var allProducts = request.IsActive.HasValue 
                ? await _productRepository.GetActiveProductsAsync(cancellationToken)
                : await _productRepository.GetAllAsync(cancellationToken);
            products.AddRange(allProducts);
        }

        var filteredProducts = products.AsQueryable();

        if (request.IsActive.HasValue)
        {
            filteredProducts = filteredProducts.Where(p => p.IsActive == request.IsActive.Value);
        }

        if (request.MinPrice.HasValue)
        {
            filteredProducts = filteredProducts.Where(p => p.Price.Amount >= request.MinPrice.Value);
        }

        if (request.MaxPrice.HasValue)
        {
            filteredProducts = filteredProducts.Where(p => p.Price.Amount <= request.MaxPrice.Value);
        }

        var productList = filteredProducts.ToList();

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

