using MediatR;
using Orders.Application.DTOs;

namespace Orders.Application.Commands;

public record ShipOrderCommand(int OrderId) : IRequest<OrderDto>;

