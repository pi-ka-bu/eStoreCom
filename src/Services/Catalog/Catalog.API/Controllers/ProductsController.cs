using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using Swashbuckle.AspNetCore.Annotations;
using System.ComponentModel.DataAnnotations;
using Catalog.Application.Commands;
using Catalog.Application.Queries;
using Catalog.Application.DTOs;
using Catalog.Application.Abstractions;
using Catalog.Application.IntegrationEvents;

namespace Catalog.API.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[SwaggerTag("Product management operations")]
public class ProductsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IEventBus _eventBus;
    private readonly ILogger<ProductsController> _logger;

    public ProductsController(IMediator mediator, IEventBus eventBus, ILogger<ProductsController> logger)
    {
        _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        _eventBus = eventBus ?? throw new ArgumentNullException(nameof(eventBus));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }



    [HttpGet]
    [SwaggerOperation(Summary = "Get all active products", Description = "Retrieves all active products with inventory information")]
    [SwaggerResponse(200, "Products retrieved successfully", typeof(IEnumerable<ProductDto>))]
    public async Task<ActionResult<IEnumerable<ProductDto>>> GetProducts()
    {
        _logger.LogInformation("Getting all products");
        var query = new GetAllProductsQuery();
        var result = await _mediator.Send(query);
        return Ok(result);
    }



    [HttpGet("{id}")]
    [SwaggerOperation(Summary = "Get product by ID", Description = "Retrieves a specific product with inventory information")]
    [SwaggerResponse(200, "Product found", typeof(ProductDto))]
    [SwaggerResponse(404, "Product not found")]
    public async Task<ActionResult<ProductDto>> GetProduct(int id)
    {
        _logger.LogInformation("Getting product with ID: {ProductId}", id);
        var query = new GetProductByIdQuery(id);
        var result = await _mediator.Send(query);
        
        if (result == null)
            return NotFound($"Product with ID {id} not found");
            
        return Ok(result);
    }



    [HttpPost]
    [SwaggerOperation(Summary = "Create a new product", Description = "Creates a new product with inventory information")]
    [SwaggerResponse(201, "Product created successfully", typeof(ProductDto))]
    [SwaggerResponse(400, "Invalid request data")]
    [SwaggerResponse(409, "Product with SKU already exists")]
    public async Task<ActionResult<ProductDto>> CreateProduct(CreateProductRequest request)
    {
        _logger.LogInformation("Creating new product with SKU: {Sku}", request.Sku);
        
        var command = new CreateProductCommand(
            request.Name,
            request.Description,
            request.Price,
            request.Sku,
            request.InitialQuantity,
            request.ReorderLevel
        );
        
        try
        {
            var result = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetProduct), new { id = result.Id }, result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating product with SKU: {Sku}", request.Sku);
            return BadRequest(ex.Message);
        }
    }



    [HttpPut("{id}")]
    [SwaggerOperation(Summary = "Update an existing product", Description = "Updates an existing product's details")]
    [SwaggerResponse(200, "Product updated successfully", typeof(ProductDto))]
    [SwaggerResponse(400, "Invalid request data")]
    [SwaggerResponse(404, "Product not found")]
    public async Task<ActionResult<ProductDto>> UpdateProduct(int id, UpdateProductRequest request)
    {
        _logger.LogInformation("Updating product with ID: {ProductId}", id);

        var command = new UpdateProductCommand(
            id,
            request.Name,
            request.Description,
            request.Price
        );

        try
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating product with ID: {ProductId}", id);
            return BadRequest(ex.Message);
        }
    }



    [HttpDelete("{id}")]
    [SwaggerOperation(Summary = "Delete a product", Description = "Marks a product as inactive (soft delete)")]
    [SwaggerResponse(204, "Product deleted successfully")]
    [SwaggerResponse(404, "Product not found")]
    public async Task<ActionResult> DeleteProduct(int id)
    {
        _logger.LogInformation("Deleting product with ID: {ProductId}", id);
        var command = new DeleteProductCommand(id);
        await _mediator.Send(command);
        return NoContent();
    }



    [HttpGet("search")]
    [SwaggerOperation(Summary = "Search products", Description = "Search products by name or description")]
    [SwaggerResponse(200, "Products found", typeof(IEnumerable<ProductDto>))]
    public async Task<ActionResult<IEnumerable<ProductDto>>> SearchProducts([FromQuery] string searchTerm)
    {
        _logger.LogInformation("Searching products with term: {SearchTerm}", searchTerm);
        var query = new SearchProductsQuery(searchTerm);
        var result = await _mediator.Send(query);
        return Ok(result);
    }



    [HttpPost("{id}/stock/add")]
    [SwaggerOperation(Summary = "Add stock", Description = "Add inventory stock to a product")]
    [SwaggerResponse(200, "Stock added successfully", typeof(ProductDto))]
    [SwaggerResponse(404, "Product not found")]
    public async Task<ActionResult<ProductDto>> AddStock(int id, [FromBody] AddStockRequest request)
    {
        _logger.LogInformation("Adding {Quantity} stock to product {ProductId}", request.Quantity, id);
        
        var command = new AddStockCommand(id, request.Quantity, request.Reason);
        
        try
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding stock to product {ProductId}", id);
            return BadRequest(ex.Message);
        }
    }



    [HttpPost("{id}/stock/remove")]
    [SwaggerOperation(Summary = "Remove stock", Description = "Remove inventory stock from a product")]
    [SwaggerResponse(200, "Stock removed successfully", typeof(ProductDto))]
    [SwaggerResponse(404, "Product not found")]
    public async Task<ActionResult<ProductDto>> RemoveStock(int id, [FromBody] RemoveStockRequest request)
    {
        _logger.LogInformation("Removing {Quantity} stock from product {ProductId}", request.Quantity, id);
        
        var command = new RemoveStockCommand(id, request.Quantity, request.Reason);
        
        try
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing stock from product {ProductId}", id);
            return BadRequest(ex.Message);
        }
    }



    [HttpGet("reorder")]
    [SwaggerOperation(Summary = "Get products needing reorder", Description = "Get products that need to be reordered")]
    [SwaggerResponse(200, "Products needing reorder", typeof(IEnumerable<ProductDto>))]
    public async Task<ActionResult<IEnumerable<ProductDto>>> GetProductsNeedingReorder()
    {
        _logger.LogInformation("Getting products needing reorder");
        var query = new GetProductsNeedingReorderQuery();
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpPost("cart/add")]
    [SwaggerOperation(Summary = "Add a product to the cart", Description = "Publishes an event to add a product to the shopping cart")]
    [SwaggerResponse(202, "Request to add product to cart has been accepted")]
    [SwaggerResponse(404, "Product not found")]
    public async Task<ActionResult> AddToCart([FromBody] AddToCartRequest request)
    {
        _logger.LogInformation("Publishing event to add product {ProductId} to cart", request.ProductId);

        var productQuery = new GetProductByIdQuery(request.ProductId);
        var product = await _mediator.Send(productQuery);

        if (product == null)
        {
            return NotFound($"Product with ID {request.ProductId} not found");
        }

        var eventMessage = new ProductAddedToCartEvent(product.Id, request.Quantity, product.Price, product.Currency);

        await _eventBus.PublishAsync(eventMessage);

        return Accepted();
    }
}

public class CreateProductRequest
{
    [Required]
    [StringLength(200, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;
    
    [StringLength(1000)]
    public string? Description { get; set; }
    
    [Required]
    [Range(0.01, 10000)]
    public decimal Price { get; set; }
    
    [Required]
    [StringLength(50, MinimumLength = 1)]
    public string Sku { get; set; } = string.Empty;
    
    [Range(0, 10000)]
    public int InitialQuantity { get; set; } = 0;
    
    [Range(0, 1000)]
    public int ReorderLevel { get; set; } = 0;
}

public class UpdateProductRequest
{
    [Required]
    [StringLength(200, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;
    
    [StringLength(1000)]
    public string? Description { get; set; }
    
    [Required]
    [Range(0.01, 10000)]
    public decimal Price { get; set; }
}

public class AddStockRequest
{
    [Required]
    [Range(1, 10000)]
    public int Quantity { get; set; }
    
    [StringLength(500)]
    public string? Reason { get; set; }
}

public class RemoveStockRequest
{
    [Required]
    [Range(1, 10000)]
    public int Quantity { get; set; }
    
    [StringLength(500)]
    public string? Reason { get; set; }
}

public class AddToCartRequest
{
    [Required]
    public int ProductId { get; set; }

    [Required]
    [Range(1, 100)]
    public int Quantity { get; set; }
}

