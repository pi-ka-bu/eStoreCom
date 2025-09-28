using MediatR;
using Catalog.Application.DTOs;

namespace Catalog.Application.Queries;

public record GetAllProductsQuery(
    int Page = 1,
    int PageSize = 10,
    bool? IsActive = null
) : IRequest<PagedResult<ProductDto>>;

public class PagedResult<T>
{
    public IEnumerable<T> Items { get; set; } = new List<T>();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
    public bool HasNextPage => Page < TotalPages;
    public bool HasPreviousPage => Page > 1;
}

