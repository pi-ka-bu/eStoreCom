using MediatR;

namespace Catalog.Domain.Events;

public record ProductUpdatedEvent(
    int ProductId,
    string Name,
    decimal Price,
    DateTime UpdatedAt
) : INotification;

