using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Catalog.Domain.Entities;
using Catalog.Domain.Repositories;
using Catalog.Infrastructure.Data;
using Catalog.Infrastructure.Repositories;

public class SimpleAddStockTest
{
    public static async Task Main()
    {
        Console.WriteLine("=== Testing AddStock Fix ===");

        // Setup in-memory database
        var options = new DbContextOptionsBuilder<CatalogDbContext>()
            .UseInMemoryDatabase("TestDb")
            .Options;

        using var context = new CatalogDbContext(options, new MockMediator());
        var repository = new ProductRepository(context);

        // Create test product
        var product = Product.Create("Test Product", "Test Description", 19.99m, "TEST-001", 5);
        await context.Products.AddAsync(product);
        await context.SaveChangesAsync();

        Console.WriteLine($"Initial quantity: {product.Inventory.Quantity}");

        // Test AddStock with our fix
        product.AddStock(10);
        await repository.UpdateAsync(product);
        await repository.SaveChangesAsync();

        // Reload from database
        var updatedProduct = await repository.GetByIdAsync(product.Id);
        Console.WriteLine($"Updated quantity: {updatedProduct?.Inventory.Quantity}");

        if (updatedProduct?.Inventory.Quantity == 15)
        {
            Console.WriteLine("✅ SUCCESS: AddStock fix is working correctly!");
            Console.WriteLine("✅ The EntityState.Modified fix resolved the immutable value object issue!");
        }
        else
        {
            Console.WriteLine("❌ FAILED: AddStock fix is not working!");
            Console.WriteLine($"❌ Expected: 15, Got: {updatedProduct?.Inventory.Quantity}");
        }
    }
}

public class MockMediator : MediatR.IMediator
{
    public Task Publish(object notification, CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }

    public Task Publish<TNotification>(TNotification notification, CancellationToken cancellationToken = default) where TNotification : MediatR.INotification
    {
        return Task.CompletedTask;
    }

    public Task<TResponse> Send<TRequest, TResponse>(TRequest request, CancellationToken cancellationToken = default) where TRequest : MediatR.IRequest<TResponse>
    {
        return Task.FromResult<TResponse>(default!);
    }

    public Task<object?> Send(object request, CancellationToken cancellationToken = default)
    {
        return Task.FromResult<object?>(null);
    }
}
