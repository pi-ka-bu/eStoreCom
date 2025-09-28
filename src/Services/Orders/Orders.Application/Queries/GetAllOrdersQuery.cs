using MediatR;
using Orders.Application.DTOs;

namespace Orders.Application.Queries;

public record GetAllOrdersQuery(
    int Page = 1,
    int PageSize = 10
) : IRequest<PagedResult<OrderDto>>;

