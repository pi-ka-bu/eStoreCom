using Orders.Application.Abstractions;
using Orders.Application.Commands;
using Orders.Application.IntegrationEvents;

namespace Orders.API.BackgroundServices;

public class CartIntegrationEventHandler : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<CartIntegrationEventHandler> _logger;

    public CartIntegrationEventHandler(IServiceProvider serviceProvider, ILogger<CartIntegrationEventHandler> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Cart Integration Event Handler is starting.");

        using var scope = _serviceProvider.CreateScope();
        var eventBus = scope.ServiceProvider.GetRequiredService<IEventBus>();

        await eventBus.SubscribeAsync<ProductAddedToCartEvent>(HandleProductAddedToCartEvent, stoppingToken);

        _logger.LogInformation("Subscribed to ProductAddedToCartEvent.");

        await Task.Delay(Timeout.Infinite, stoppingToken);
    }

    private async Task HandleProductAddedToCartEvent(ProductAddedToCartEvent @event)
    {
        _logger.LogInformation("Handling ProductAddedToCartEvent for ProductId: {ProductId}", @event.ProductId);

        using var scope = _serviceProvider.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<MediatR.IMediator>();

        var command = new AddToCartCommand(@event.ProductId, @event.Quantity, @event.UnitPrice, @event.Currency);
        await mediator.Send(command);

        _logger.LogInformation("Successfully processed ProductAddedToCartEvent for ProductId: {ProductId}", @event.ProductId);
    }
}
