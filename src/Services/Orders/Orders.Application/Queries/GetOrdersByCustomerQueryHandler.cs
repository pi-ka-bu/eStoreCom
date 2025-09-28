using MediatR;
using Orders.Application.DTOs;
using Orders.Domain.Repositories;
using Orders.Domain.ValueObjects;

namespace Orders.Application.Queries;

public class GetOrdersByCustomerQueryHandler : IRequestHandler<GetOrdersByCustomerQuery, PagedResult<OrderDto>>
{
    private readonly IOrderRepository _orderRepository;

    public GetOrdersByCustomerQueryHandler(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<PagedResult<OrderDto>> Handle(GetOrdersByCustomerQuery request, CancellationToken cancellationToken)
    {
        var customerId = CustomerId.Create(request.CustomerId);

        if (customerId == null)
        {
            return new PagedResult<OrderDto>(new List<OrderDto>(), 0, request.Page, request.PageSize);
        }

        var (orders, totalCount) = await _orderRepository.GetByCustomerIdAsync(customerId, request.Page, request.PageSize);

        var orderDtos = orders.Select(o => new OrderDto
        {
            Id = o.Id,
            CustomerId = o.CustomerId.Value,
            Status = o.Status.ToString(),
            TotalAmount = o.TotalAmount.Amount,
            Currency = o.TotalAmount.Currency,
            CreatedAt = o.CreatedAt,
            UpdatedAt = o.UpdatedAt,
            Items = o.Items.Select(i => new OrderItemDto
            {
                Id = i.Id,
                ProductId = i.ProductId,
                ProductName = i.ProductName,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice.Amount,
                TotalPrice = i.TotalPrice.Amount
            }).ToList()
        }).ToList();

        return new PagedResult<OrderDto>(orderDtos, totalCount, request.Page, request.PageSize);
    }
}
