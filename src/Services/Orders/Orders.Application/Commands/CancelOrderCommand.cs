using MediatR;
using Orders.Application.DTOs;

namespace Orders.Application.Commands;

public record CancelOrderCommand(
    int OrderId,
    string? Reason = null
) : IRequest<OrderDto>;

