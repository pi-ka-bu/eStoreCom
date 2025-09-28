using MediatR;
using Catalog.Application.Commands;
using Catalog.Domain.Repositories;
using Catalog.Domain.Exceptions;

namespace Catalog.Application.Handlers;

public class ActivateProductCommandHandler : IRequestHandler<ActivateProductCommand, bool>
{
    private readonly IProductRepository _productRepository;

    public ActivateProductCommandHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository ?? throw new ArgumentNullException(nameof(productRepository));
    }

    public async Task<bool> Handle(ActivateProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(request.Id, cancellationToken);
        
        if (product == null)
            throw new DomainException($"Product with ID {request.Id} not found");

        product.Activate();

        await _productRepository.UpdateAsync(product, cancellationToken);
        await _productRepository.SaveChangesAsync(cancellationToken);

        return true;
    }
}

