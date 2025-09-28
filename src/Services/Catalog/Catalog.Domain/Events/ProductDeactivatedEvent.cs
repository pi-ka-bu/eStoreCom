using MediatR;

namespace Catalog.Domain.Events;

public record ProductDeactivatedEvent(
    int ProductId,
    string Name,
    DateTime DeactivatedAt
) : INotification;

