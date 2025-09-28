using MediatR;
using Orders.Application.DTOs;
using Orders.Domain.Repositories;
using Orders.Domain.Entities;

namespace Orders.Application.Commands;

public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, OrderDto>
{
    private readonly IOrderRepository _orderRepository;

    public CreateOrderCommandHandler(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<OrderDto> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        var order = Order.Create(request.CustomerId);

        foreach (var item in request.Items)
        {
            // In a real system, you'd get the product name from the Catalog service
            var productName = $"Product {item.ProductId}";
            order.AddItem(item.ProductId, productName, item.Quantity, item.UnitPrice);
        }

        await _orderRepository.AddAsync(order);

        return new OrderDto { Id = order.Id, /* ... map other properties ... */ };
    }
}
