using MediatR;
using Orders.Application.Commands;
using Orders.Application.DTOs;
using Orders.Domain.Repositories;
using Orders.Domain.Exceptions;

namespace Orders.Application.Handlers;

public class CancelOrderCommandHandler : IRequestHandler<CancelOrderCommand, OrderDto>
{
    private readonly IOrderRepository _orderRepository;

    public CancelOrderCommandHandler(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository ?? throw new ArgumentNullException(nameof(orderRepository));
    }

    public async Task<OrderDto> Handle(CancelOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await _orderRepository.GetByIdAsync(request.OrderId, cancellationToken);
        
        if (order == null)
            throw new DomainException($"Order with ID {request.OrderId} not found");

        order.Cancel(request.Reason ?? "Cancelled by user");

        await _orderRepository.UpdateAsync(order, cancellationToken);
        await _orderRepository.SaveChangesAsync(cancellationToken);

        return order.ToDto();
    }
}

