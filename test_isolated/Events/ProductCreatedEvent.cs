using MediatR;

namespace Catalog.Domain.Events;

public record ProductCreatedEvent(
    int ProductId,
    string Name,
    string Sku,
    decimal Price,
    DateTime CreatedAt
) : INotification;

