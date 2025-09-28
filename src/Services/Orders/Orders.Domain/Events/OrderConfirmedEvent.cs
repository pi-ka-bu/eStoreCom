using MediatR;

namespace Orders.Domain.Events;

public record OrderConfirmedEvent(
    int OrderId,
    string CustomerId,
    decimal TotalAmount,
    DateTime ConfirmedAt
) : INotification;

