using Catalog.Application.Abstractions;
using StackExchange.Redis;
using System.Text.Json;

namespace Catalog.Infrastructure.EventBus;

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
}
