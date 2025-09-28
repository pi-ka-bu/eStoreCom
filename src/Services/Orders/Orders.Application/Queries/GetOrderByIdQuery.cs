using MediatR;
using Orders.Application.DTOs;

namespace Orders.Application.Queries;

public record GetOrderByIdQuery(int Id) : IRequest<OrderDto?>;

