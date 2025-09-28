using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using Catalog.Domain.Repositories;
using Catalog.Domain.Services;
using Catalog.Application.Abstractions;
using Catalog.Infrastructure.Data;
using Catalog.Infrastructure.EventBus;
using Catalog.Infrastructure.Repositories;
using Catalog.Infrastructure.Services;

namespace Catalog.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {

        var connectionString = configuration.GetConnectionString("CatalogDb") 
            ?? configuration.GetConnectionString("CatalogDbLocalDB")
            ?? throw new InvalidOperationException("No valid connection string found for CatalogDb");

        services.AddDbContext<CatalogDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<IProductRepository, ProductRepository>();

        services.AddScoped<IProductDomainService, ProductDomainServiceImpl>();

        services.AddScoped<IEventBus, RedisEventBus>();

        return services;
    }
}

