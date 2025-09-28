using MediatR;
using Orders.Application.Commands;
using Orders.Application.DTOs;
using Orders.Domain.Repositories;
using Orders.Domain.Services;
using Orders.Domain.Exceptions;

namespace Orders.Application.Handlers;

public class AddOrderItemCommandHandler : IRequestHandler<AddOrderItemCommand, OrderDto>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IOrderDomainService _orderDomainService;

    public AddOrderItemCommandHandler(
        IOrderRepository orderRepository,
        IOrderDomainService orderDomainService)
    {
        _orderRepository = orderRepository ?? throw new ArgumentNullException(nameof(orderRepository));
        _orderDomainService = orderDomainService ?? throw new ArgumentNullException(nameof(orderDomainService));
    }

    public async Task<OrderDto> Handle(AddOrderItemCommand request, CancellationToken cancellationToken)
    {

        var order = await _orderRepository.GetByIdAsync(request.OrderId, cancellationToken);
        
        if (order == null)
            throw new DomainException($"Order with ID {request.OrderId} not found");

        var isAvailable = await _orderDomainService.IsProductAvailableAsync(request.ProductId, cancellationToken);
        if (!isAvailable)
            throw new DomainException($"Product with ID {request.ProductId} is not available");

        var productPrice = await _orderDomainService.GetProductPriceAsync(request.ProductId, cancellationToken);
        var productName = await _orderDomainService.GetProductNameAsync(request.ProductId, cancellationToken);

        order.AddItem(request.ProductId, productName, request.Quantity, productPrice);

        await _orderRepository.UpdateAsync(order, cancellationToken);
        await _orderRepository.SaveChangesAsync(cancellationToken);

        return order.ToDto();
    }
}

