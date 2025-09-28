using MediatR;
using Orders.Application.DTOs;

namespace Orders.Application.Commands;

public record UpdateOrderItemCommand(
    int OrderId,
    int ProductId,
    int Quantity
) : IRequest<OrderDto>;

