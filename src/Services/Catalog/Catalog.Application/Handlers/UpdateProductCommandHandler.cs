using MediatR;
using Catalog.Application.Commands;
using Catalog.Application.DTOs;
using Catalog.Domain.Repositories;
using Catalog.Domain.ValueObjects;
using Catalog.Domain.Exceptions;

namespace Catalog.Application.Handlers;

public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, ProductDto>
{
    private readonly IProductRepository _productRepository;

    public UpdateProductCommandHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository ?? throw new ArgumentNullException(nameof(productRepository));
    }

    public async Task<ProductDto> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {

        var product = await _productRepository.GetByIdAsync(request.Id, cancellationToken);
        
        if (product == null)
            throw new DomainException($"Product with ID {request.Id} not found");

        product.UpdateDetails(request.Name, request.Description);

        var newPrice = Money.Create(request.Price);
        if (product.Price.Amount != newPrice.Amount)
        {
            product.UpdatePrice(newPrice);
        }

        await _productRepository.UpdateAsync(product, cancellationToken);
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
            CreatedAt = product.CreatedAt,
            UpdatedAt = product.UpdatedAt
        };
    }
}

