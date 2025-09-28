using MediatR;
using Orders.Application.Commands;
using Orders.Application.DTOs;
using Orders.Domain.Entities;
using Orders.Domain.Repositories;
using Orders.Domain.Services;
using Orders.Domain.Exceptions;

namespace Orders.Application.Handlers;

public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, OrderDto>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IOrderDomainService _orderDomainService;

    public CreateOrderCommandHandler(
        IOrderRepository orderRepository,
        IOrderDomainService orderDomainService)
    {
        _orderRepository = orderRepository ?? throw new ArgumentNullException(nameof(orderRepository));
        _orderDomainService = orderDomainService ?? throw new ArgumentNullException(nameof(orderDomainService));
    }

    public async Task<OrderDto> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {

        var order = Order.Create(request.CustomerId);

        foreach (var itemDto in request.Items)
        {

            var isAvailable = await _orderDomainService.IsProductAvailableAsync(itemDto.ProductId, cancellationToken);
            if (!isAvailable)
                throw new DomainException($"Product with ID {itemDto.ProductId} is not available");

            var productPrice = await _orderDomainService.GetProductPriceAsync(itemDto.ProductId, cancellationToken);
            var productName = await _orderDomainService.GetProductNameAsync(itemDto.ProductId, cancellationToken);

            order.AddItem(itemDto.ProductId, productName, itemDto.Quantity, productPrice);
        }

        await _orderRepository.AddAsync(order, cancellationToken);
        await _orderRepository.SaveChangesAsync(cancellationToken);

        return order.ToDto();
    }
}

