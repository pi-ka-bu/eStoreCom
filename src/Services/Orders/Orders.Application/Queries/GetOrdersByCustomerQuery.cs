using MediatR;
using Orders.Application.DTOs;

namespace Orders.Application.Queries;

public record GetOrdersByCustomerQuery(
    string CustomerId,
    int Page = 1,
    int PageSize = 10
) : IRequest<PagedResult<OrderDto>>;

