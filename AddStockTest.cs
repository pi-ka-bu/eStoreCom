using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Catalog.Domain.Entities;
using Catalog.Domain.Repositories;
using Catalog.Infrastructure.Data;
using Catalog.Infrastructure.Repositories;
using Microsoft.Extensions.Logging;
using Moq;

public class AddStockTest
{
    public static async Task Main()
    {
        Console.WriteLine("=== Testing AddStock Fix ===");

        // Setup in-memory database
        var serviceProvider = new ServiceCollection()
            .AddLogging(builder => builder.AddConsole())
            .AddDbContext<CatalogDbContext>(options =>
                options.UseInMemoryDatabase("TestDb"))
            .AddScoped<IProductRepository, ProductRepository>()
            .BuildServiceProvider();

        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<CatalogDbContext>();
        var repository = scope.ServiceProvider.GetRequiredService<IProductRepository>();

        // Create test product
        var product = Product.Create("Test Product", "Test Description", 19.99m, "TEST-001", 5);
        await context.Products.AddAsync(product);
        await context.SaveChangesAsync();

        Console.WriteLine($"Initial quantity: {product.Inventory.Quantity}");

        // Test AddStock
        product.AddStock(10);
        await repository.UpdateAsync(product);
        await repository.SaveChangesAsync();

        // Reload from database
        var updatedProduct = await repository.GetByIdAsync(product.Id);
        Console.WriteLine($"Updated quantity: {updatedProduct?.Inventory.Quantity}");

        if (updatedProduct?.Inventory.Quantity == 15)
        {
            Console.WriteLine("✅ AddStock fix is working correctly!");
        }
        else
        {
            Console.WriteLine("❌ AddStock fix is not working!");
        }
    }
}
