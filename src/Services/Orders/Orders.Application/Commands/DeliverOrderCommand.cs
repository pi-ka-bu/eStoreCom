using MediatR;
using Orders.Application.DTOs;

namespace Orders.Application.Commands;

public record DeliverOrderCommand(int OrderId) : IRequest<OrderDto>;

