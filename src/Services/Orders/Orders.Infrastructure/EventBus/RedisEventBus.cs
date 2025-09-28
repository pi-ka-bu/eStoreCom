using Orders.Application.Abstractions;
using StackExchange.Redis;
using System.Text.Json;

namespace Orders.Infrastructure.EventBus;

public class RedisEventBus : IEventBus
{
    private readonly IConnectionMultiplexer _redis;

    public RedisEventBus(IConnectionMultiplexer redis)
    {
        _redis = redis;
    }

    public async Task PublishAsync<T>(T message, CancellationToken cancellationToken = default)
    {
        var subscriber = _redis.GetSubscriber();
        var channel = new RedisChannel(typeof(T).Name, RedisChannel.PatternMode.Auto);
        var payload = JsonSerializer.Serialize(message);
        
        await subscriber.PublishAsync(channel, payload);
    }

    public async Task SubscribeAsync<T>(Func<T, Task> handler, CancellationToken cancellationToken = default)
    {
        var subscriber = _redis.GetSubscriber();
        var channel = new RedisChannel(typeof(T).Name, RedisChannel.PatternMode.Auto);

        await subscriber.SubscribeAsync(channel, async (ch, value) =>
        {
            var message = JsonSerializer.Deserialize<T>(value);
            if (message != null)
            {
                await handler(message);
            }
        });
    }
}
