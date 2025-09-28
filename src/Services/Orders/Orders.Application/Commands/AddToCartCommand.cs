using MediatR;
using Orders.Application.DTOs;

namespace Orders.Application.Commands;

public record AddToCartCommand(
    int ProductId,
    int Quantity,
    decimal UnitPrice,
    string Currency
) : IRequest<CartDto>;
