using MediatR;
using Catalog.Application.Commands;
using Catalog.Application.DTOs;
using Catalog.Domain.Entities;
using Catalog.Domain.Repositories;
using Catalog.Domain.Services;
using Catalog.Domain.ValueObjects;
using Catalog.Domain.Exceptions;

namespace Catalog.Application.Handlers;

public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, ProductDto>
{
    private readonly IProductRepository _productRepository;
    private readonly IProductDomainService _productDomainService;

    public CreateProductCommandHandler(
        IProductRepository productRepository,
        IProductDomainService productDomainService)
    {
        _productRepository = productRepository ?? throw new ArgumentNullException(nameof(productRepository));
        _productDomainService = productDomainService ?? throw new ArgumentNullException(nameof(productDomainService));
    }

    public async Task<ProductDto> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {

        var sku = Sku.Create(request.Sku) ?? throw new DomainException($"Invalid SKU format: '{request.Sku}'");
        var isSkuUnique = await _productDomainService.IsSkuUniqueAsync(sku, cancellationToken: cancellationToken);
        
        if (!isSkuUnique)
            throw new DomainException($"A product with SKU '{request.Sku}' already exists");

        var product = Product.Create(
            request.Name,
            request.Description,
            request.Price,
            request.Sku,
            request.InitialQuantity
        );

        if (request.ReorderLevel > 0)
        {
            product.UpdateReorderLevel(request.ReorderLevel);
        }

        await _productRepository.AddAsync(product, cancellationToken);
        await _productRepository.SaveChangesAsync(cancellationToken);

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

