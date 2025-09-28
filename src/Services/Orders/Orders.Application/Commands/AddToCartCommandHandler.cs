using MediatR;
using Orders.Application.DTOs;
using Orders.Domain.Repositories;
using Orders.Domain.Entities;
using Orders.Domain.ValueObjects;

namespace Orders.Application.Commands;

public class AddToCartCommandHandler : IRequestHandler<AddToCartCommand, CartDto>
{
    private readonly IOrderRepository _orderRepository;

    public AddToCartCommandHandler(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<CartDto> Handle(AddToCartCommand request, CancellationToken cancellationToken)
    {
        // This logic simulates a shopping cart by using a pending order for a default customer.
        const string defaultCartUser = "default-cart-user";
        var customerId = CustomerId.Create(defaultCartUser)!;
        var customerOrders = await _orderRepository.GetByCustomerIdAsync(customerId);

        var order = customerOrders.FirstOrDefault(o => o.Status == OrderStatus.Pending);

        if (order == null)
        {
            order = Order.Create(defaultCartUser);
            await _orderRepository.AddAsync(order);
        }

        // In a real system, you might fetch the product name from the Catalog service.
        // For now, we'll use a placeholder.
        var productName = $"Product {request.ProductId}";

        order.AddItem(request.ProductId, productName, request.Quantity, request.UnitPrice);

        await _orderRepository.UpdateAsync(order);

        // Map the updated order to a CartDto
        var cartDto = new CartDto
        {
            Items = order.Items.Select(i => new CartItemDto
            {
                ProductId = i.ProductId,
                ProductName = i.ProductName,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice.Amount,
                Currency = i.UnitPrice.Currency,
                TotalPrice = i.TotalPrice.Amount
            }).ToList(),
            TotalAmount = order.TotalAmount.Amount,
            TotalItems = order.Items.Sum(i => i.Quantity),
            Currency = order.TotalAmount.Currency
        };

        return cartDto;
    }
}
