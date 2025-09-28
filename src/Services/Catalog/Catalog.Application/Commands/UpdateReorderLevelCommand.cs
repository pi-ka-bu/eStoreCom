using MediatR;
using Catalog.Application.DTOs;

namespace Catalog.Application.Commands;



public record UpdateReorderLevelCommand(
    int ProductId,
    int ReorderLevel
) : IRequest<ProductDto>;

