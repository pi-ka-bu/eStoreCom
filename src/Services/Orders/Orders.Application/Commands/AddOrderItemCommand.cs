using MediatR;
using Orders.Application.DTOs;

namespace Orders.Application.Commands;

public record AddOrderItemCommand(
    int OrderId,
    int ProductId,
    int Quantity,
    decimal UnitPrice
) : IRequest<OrderDto>;

