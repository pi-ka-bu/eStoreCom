using MediatR;
using Catalog.Application.DTOs;

namespace Catalog.Application.Commands;

public record CreateProductCommand(
    string Name,
    string? Description,
    decimal Price,
    string Sku,
    int InitialQuantity = 0,
    int ReorderLevel = 0
) : IRequest<ProductDto>;

