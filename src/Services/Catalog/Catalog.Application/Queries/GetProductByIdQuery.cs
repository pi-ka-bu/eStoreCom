using MediatR;
using Catalog.Application.DTOs;

namespace Catalog.Application.Queries;

public record GetProductByIdQuery(int Id) : IRequest<ProductDto?>;

