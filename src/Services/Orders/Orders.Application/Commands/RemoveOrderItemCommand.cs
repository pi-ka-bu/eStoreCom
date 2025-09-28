using MediatR;
using Orders.Application.DTOs;

namespace Orders.Application.Commands;

public record RemoveOrderItemCommand(
    int OrderId,
    int ProductId
) : IRequest<OrderDto>;

