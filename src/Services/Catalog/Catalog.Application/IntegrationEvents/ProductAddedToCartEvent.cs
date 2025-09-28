namespace Catalog.Application.IntegrationEvents;

public record ProductAddedToCartEvent(
    int ProductId,
    int Quantity,
    decimal UnitPrice,
    string Currency
);
