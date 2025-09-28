using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using Orders.Domain.Repositories;
using Orders.Domain.Services;
using Orders.Application.Abstractions;
using Orders.Infrastructure.Data;
using Orders.Infrastructure.EventBus;
using Orders.Infrastructure.Repositories;
using Orders.Infrastructure.Services;

namespace Orders.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {

        var connectionString = configuration.GetConnectionString("OrdersDb") 
            ?? configuration.GetConnectionString("OrdersDbLocalDB")
            ?? throw new InvalidOperationException("No valid connection string found for OrdersDb");

        services.AddDbContext<OrdersDbContext>(options =>
            options.UseSqlServer(connectionString, b => b.MigrationsAssembly("Orders.Infrastructure")));

        services.AddScoped<IOrderRepository, OrderRepository>();

        services.AddScoped<IOrderDomainService, OrderDomainServiceImpl>();

        services.AddScoped<IEventBus, RedisEventBus>();

        return services;
    }
}

