using MediatR;
using Microsoft.Extensions.Logging;
using Catalog.Application.Commands;
using Catalog.Application.DTOs;
using Catalog.Domain.Repositories;
using Catalog.Domain.Exceptions;

namespace Catalog.Application.Handlers;



public class UpdateReorderLevelCommandHandler : IRequestHandler<UpdateReorderLevelCommand, ProductDto>
{
    private readonly IProductRepository _productRepository;
    private readonly ILogger<UpdateReorderLevelCommandHandler> _logger;

    public UpdateReorderLevelCommandHandler(
        IProductRepository productRepository,
        ILogger<UpdateReorderLevelCommandHandler> logger)
    {
        _productRepository = productRepository ?? throw new ArgumentNullException(nameof(productRepository));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<ProductDto> Handle(UpdateReorderLevelCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Updating reorder level for product {ProductId} to {ReorderLevel}", 
            request.ProductId, request.ReorderLevel);

        var product = await _productRepository.GetByIdAsync(request.ProductId, cancellationToken);
        if (product == null)
            throw new DomainException($"Product with ID {request.ProductId} not found");

        product.UpdateReorderLevel(request.ReorderLevel);

        await _productRepository.UpdateAsync(product, cancellationToken);
        await _productRepository.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Successfully updated reorder level for product {ProductId} to {ReorderLevel}", 
            request.ProductId, request.ReorderLevel);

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

