using MediatR;
using Orders.Application.DTOs;

namespace Orders.Application.Commands;

public record CreateOrderCommand(
    string CustomerId,
    List<CreateOrderItemDto> Items
) : IRequest<OrderDto>;

