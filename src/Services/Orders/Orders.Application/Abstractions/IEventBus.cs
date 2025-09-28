namespace Orders.Application.Abstractions;

public interface IEventBus
{
    Task PublishAsync<T>(T message, CancellationToken cancellationToken = default);
    Task SubscribeAsync<T>(Func<T, Task> handler, CancellationToken cancellationToken = default);
}
