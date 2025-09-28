using MediatR;
using Catalog.Application.DTOs;

namespace Catalog.Application.Commands;



public record AddStockCommand(
    int ProductId,
    int Quantity,
    string? Reason = null
) : IRequest<ProductDto>;

