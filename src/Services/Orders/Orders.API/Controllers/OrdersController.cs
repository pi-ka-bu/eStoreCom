using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using MediatR;
using Orders.Application.DTOs;
using Orders.Application.Queries;
using Orders.Application.Commands;
// using Orders.Contracts.Orders; 
namespace Orders.API.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(IMediator mediator, ILogger<OrdersController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<OrderDto>>> GetOrders()
    {
        var query = new GetAllOrdersQuery();
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<OrderDto>> GetOrder(int id)
    {
        var query = new GetOrderByIdQuery(id);
        var result = await _mediator.Send(query);
        return result != null ? Ok(result) : NotFound();
    }



    [HttpGet("customer/{customerId}")]
    public async Task<ActionResult<PagedResult<OrderDto>>> GetOrdersByCustomer(string customerId, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var query = new GetOrdersByCustomerQuery(customerId, page, pageSize);
        var result = await _mediator.Send(query);
        return Ok(result);
    }



    [HttpPost]
    public async Task<ActionResult<OrderDto>> CreateOrder([FromBody] CreateOrderRequest request)
    {
        var command = new CreateOrderCommand(request.CustomerId, request.Items.Select(i => new CreateOrderItemDto(i.ProductId, i.Quantity, i.UnitPrice)).ToList());
        var result = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetOrder), new { id = result.Id }, result);
    }

    [HttpPost("{id}/items")]
    public async Task<ActionResult<OrderDto>> AddOrderItem(int id, [FromBody] AddOrderItemRequest request)
    {
        var command = new AddOrderItemCommand(id, request.ProductId, request.Quantity, request.UnitPrice);
        var result = await _mediator.Send(command);
        return Ok(result);
    }

    [HttpPut("{id}/confirm")]
    public async Task<ActionResult<OrderDto>> ConfirmOrder(int id)
    {
        var command = new UpdateOrderStatusCommand(id, Domain.Entities.OrderStatus.Confirmed);
        var result = await _mediator.Send(command);
        return Ok(result);
    }

    [HttpPut("{id}/cancel")]
    public async Task<ActionResult<OrderDto>> CancelOrder(int id, [FromBody] CancelOrderRequest? request = null)
    {
        var command = new UpdateOrderStatusCommand(id, Domain.Entities.OrderStatus.Cancelled);
        var result = await _mediator.Send(command);
        return Ok(result);
    }

    [HttpDelete("{orderId}/items/{itemId}")]
    public async Task<ActionResult<OrderDto>> RemoveOrderItem(int orderId, int itemId)
    {
        var command = new RemoveOrderItemCommand(orderId, itemId);
        var result = await _mediator.Send(command);
        return Ok(result);
    }
}


public class CreateOrderRequest
{
    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string CustomerId { get; set; } = string.Empty;
    
    [Required]
    [MinLength(1, ErrorMessage = "At least one item is required")]
    public List<CreateOrderItemRequest> Items { get; set; } = new();
}

public class CreateOrderItemRequest
{
    [Required]
    [Range(1, int.MaxValue)]
    public int ProductId { get; set; }
    
    [Required]
    [Range(1, 1000)]
    public int Quantity { get; set; }
    
    [Required]
    [Range(0.01, 10000)]
    public decimal UnitPrice { get; set; }
}

public class AddOrderItemRequest
{
    [Required]
    [Range(1, int.MaxValue)]
    public int ProductId { get; set; }
    
    [Required]
    [Range(1, 1000)]
    public int Quantity { get; set; }
    
    [Required]
    [Range(0.01, 10000)]
    public decimal UnitPrice { get; set; }
}

public class CancelOrderRequest
{
    public string? Reason { get; set; }
}

