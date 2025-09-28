using MediatR;
using Microsoft.Extensions.Logging;
using Catalog.Application.Commands;
using Catalog.Application.DTOs;
using Catalog.Domain.Repositories;
using Catalog.Domain.Exceptions;

namespace Catalog.Application.Handlers;



public class AddStockCommandHandler : IRequestHandler<AddStockCommand, ProductDto>
{
    private readonly IProductRepository _productRepository;
    private readonly ILogger<AddStockCommandHandler> _logger;

    public AddStockCommandHandler(
        IProductRepository productRepository,
        ILogger<AddStockCommandHandler> logger)
    {
        _productRepository = productRepository ?? throw new ArgumentNullException(nameof(productRepository));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<ProductDto> Handle(AddStockCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Adding {Quantity} units of stock to product {ProductId}. Reason: {Reason}", 
            request.Quantity, request.ProductId, request.Reason ?? "Not specified");

        var product = await _productRepository.GetByIdAsync(request.ProductId, cancellationToken);
        if (product == null)
            throw new DomainException($"Product with ID {request.ProductId} not found");

        product.AddStock(request.Quantity);

        await _productRepository.UpdateAsync(product, cancellationToken);
        await _productRepository.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Successfully added {Quantity} units of stock to product {ProductId}. New quantity: {NewQuantity}", 
            request.Quantity, request.ProductId, product.Inventory.Quantity);

        return new ProductDto
        {
            Id = product.Id,
            Name = product.Name.Value,
            Description = product.Description,
            Price = product.Price.Amount,
            Currency = product.Price.Currency,
            Sku = product.Sku.Value,
            IsActive = product.IsActive,
            Quantity = product.Inventory.Quantity,
            ReorderLevel = product.Inventory.ReorderLevel,
            IsInStock = product.Inventory.IsInStock,
            NeedsReorder = product.Inventory.NeedsReorder,
            CreatedAt = product.CreatedAt,
            UpdatedAt = product.UpdatedAt
        };
    }
}

