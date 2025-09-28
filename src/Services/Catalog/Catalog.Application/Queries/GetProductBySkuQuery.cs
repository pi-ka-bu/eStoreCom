using MediatR;
using Catalog.Application.DTOs;

namespace Catalog.Application.Queries;

public record GetProductBySkuQuery(string Sku) : IRequest<ProductDto?>;

