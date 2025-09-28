using MediatR;

namespace Orders.Domain.Events;

public record OrderCancelledEvent(
    int OrderId,
    string CustomerId,
    string Reason,
    DateTime CancelledAt
) : INotification;

