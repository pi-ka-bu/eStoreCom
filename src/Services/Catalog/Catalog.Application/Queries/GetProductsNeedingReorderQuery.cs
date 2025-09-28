using MediatR;
using Catalog.Application.DTOs;

namespace Catalog.Application.Queries;



public record GetProductsNeedingReorderQuery() : IRequest<IEnumerable<ProductDto>>;

