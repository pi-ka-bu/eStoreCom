using MediatR;
using Orders.Application.Queries;
using Orders.Application.DTOs;
using Orders.Domain.Repositories;
using Orders.Domain.ValueObjects;

namespace Orders.Application.Handlers;

public class GetOrdersByCustomerQueryHandler : IRequestHandler<GetOrdersByCustomerQuery, PagedResult<OrderDto>>
{
    private readonly IOrderRepository _orderRepository;

    public GetOrdersByCustomerQueryHandler(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository ?? throw new ArgumentNullException(nameof(orderRepository));
    }
    // public PagedResult() { }

    // public async Task<PagedResult<OrderDto>> Handle(GetOrdersByCustomerQuery request, CancellationToken cancellationToken)
    // {
    //     var customerId = CustomerId.Create(request.CustomerId);
    //     var orders = await _orderRepository.GetByCustomerIdAsync(customerId, cancellationToken);
        
    //     var orderList = orders.ToList();

    //     var skip = (request.Page - 1) * request.PageSize;
    //     var pagedOrders = orderList
    //         .Skip(skip)
    //         .Take(request.PageSize)
    //         .Select(order => order.ToDto());

    //     return new PagedResult<OrderDto>
    //     {
    //         Items = pagedOrders,
    //         TotalCount = orderList.Count,
    //         Page = request.Page,
    //         PageSize = request.PageSize
    //     };
    // }
    public async Task<PagedResult<OrderDto>> Handle(GetOrdersByCustomerQuery request, CancellationToken cancellationToken)
    {
        var customerId = CustomerId.Create(request.CustomerId);
        var orders = await _orderRepository.GetByCustomerIdAsync(customerId, cancellationToken);

        var orderList = orders.ToList();

        var skip = (request.Page - 1) * request.PageSize;
        var pagedOrders = orderList
            .Skip(skip)
            .Take(request.PageSize)
            .Select(order => order.ToDto())
            .ToList(); // materialize to IEnumerable<OrderDto>

        return new PagedResult<OrderDto>(
            pagedOrders,
            orderList.Count,
            request.Page,
            request.PageSize
        );
    }
}

