using MediatR;
using Orders.Application.DTOs;
using Orders.Domain.Entities;

namespace Orders.Application.Queries;

public record GetOrdersByStatusQuery(OrderStatus Status) : IRequest<IEnumerable<OrderDto>>;

