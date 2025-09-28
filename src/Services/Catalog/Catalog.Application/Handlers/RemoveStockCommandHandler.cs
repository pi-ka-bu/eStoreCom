using MediatR;
using Microsoft.Extensions.Logging;
using Catalog.Application.Commands;
using Catalog.Application.DTOs;
using Catalog.Domain.Repositories;
using Catalog.Domain.Exceptions;

namespace Catalog.Application.Handlers;



public class RemoveStockCommandHandler : IRequestHandler<RemoveStockCommand, ProductDto>
{
    private readonly IProductRepository _productRepository;
    private readonly ILogger<RemoveStockCommandHandler> _logger;

    public RemoveStockCommandHandler(
        IProductRepository productRepository,
        ILogger<RemoveStockCommandHandler> logger)
    {
        _productRepository = productRepository ?? throw new ArgumentNullException(nameof(productRepository));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<ProductDto> Handle(RemoveStockCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Removing {Quantity} units of stock from product {ProductId}. Reason: {Reason}", 
            request.Quantity, request.ProductId, request.Reason ?? "Not specified");

        var product = await _productRepository.GetByIdAsync(request.ProductId, cancellationToken);
        if (product == null)
            throw new DomainException($"Product with ID {request.ProductId} not found");

        product.RemoveStock(request.Quantity);

        await _productRepository.UpdateAsync(product, cancellationToken);
        await _productRepository.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Successfully removed {Quantity} units of stock from product {ProductId}. New quantity: {NewQuantity}", 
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

