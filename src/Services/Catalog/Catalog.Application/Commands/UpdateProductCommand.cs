using MediatR;
using Catalog.Application.DTOs;

namespace Catalog.Application.Commands;

public record UpdateProductCommand(
    int Id,
    string Name,
    string? Description,
    decimal Price
) : IRequest<ProductDto>;

