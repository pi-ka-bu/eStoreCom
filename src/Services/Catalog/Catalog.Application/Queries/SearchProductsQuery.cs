using MediatR;
using Catalog.Application.DTOs;

namespace Catalog.Application.Queries;

public record SearchProductsQuery(
    string? SearchTerm = null,
    bool? IsActive = null,
    decimal? MinPrice = null,
    decimal? MaxPrice = null,
    int Page = 1,
    int PageSize = 10
) : IRequest<PagedResult<ProductDto>>;

