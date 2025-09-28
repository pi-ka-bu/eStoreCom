using MediatR;
using Orders.Domain.Entities;

namespace Orders.Application.Commands
{
    //public OrderStatus OrderStatus { Pending, Processing, Shipped, Delivered, Cancelled }

    public record UpdateOrderStatusCommand(int OrderId, OrderStatus NewStatus) : IRequest<Unit>;
}
