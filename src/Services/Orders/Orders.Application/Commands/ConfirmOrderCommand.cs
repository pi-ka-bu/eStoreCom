using MediatR;
using Orders.Application.DTOs;

namespace Orders.Application.Commands;

public record ConfirmOrderCommand(int OrderId) : IRequest<OrderDto>;

