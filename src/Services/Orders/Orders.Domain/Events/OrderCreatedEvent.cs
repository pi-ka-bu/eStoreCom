using MediatR;

namespace Orders.Domain.Events;

public record OrderCreatedEvent(
    int OrderId,
    string CustomerId,
    decimal TotalAmount,
    DateTime CreatedAt
) : INotification;

