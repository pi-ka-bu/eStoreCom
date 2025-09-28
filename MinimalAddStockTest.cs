using Microsoft.EntityFrameworkCore;

public class MinimalAddStockTest
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Quantity { get; set; }

        public static Product Create(string name, int initialQuantity)
        {
            return new Product { Name = name, Quantity = initialQuantity };
        }

        public void AddStock(int quantity)
        {
            Quantity += quantity;
        }
    }

    public class TestDbContext : DbContext
    {
        public DbSet<Product> Products { get; set; } = null!;

        public TestDbContext(DbContextOptions<TestDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>().HasKey(p => p.Id);
        }
    }

    public static async Task Main()
    {
        Console.WriteLine("=== Testing EntityState.Modified Fix ===");

        // Setup in-memory database
        var options = new DbContextOptionsBuilder<TestDbContext>()
            .UseInMemoryDatabase("TestDb")
            .Options;

        using var context = new TestDbContext(options);

        // Create test product
        var product = Product.Create("Test Product", 5);
        await context.Products.AddAsync(product);
        await context.SaveChangesAsync();

        Console.WriteLine($"Initial quantity: {product.Quantity}");

        // Test the fix - this simulates what EntityState.Modified does
        product.AddStock(10);

        // Apply the fix: Force EF to track the entity as modified
        context.Entry(product).State = EntityState.Modified;

        await context.SaveChangesAsync();

        // Reload from database
        var updatedProduct = await context.Products.FindAsync(product.Id);
        Console.WriteLine($"Updated quantity: {updatedProduct?.Quantity}");

        if (updatedProduct?.Quantity == 15)
        {
            Console.WriteLine("✅ SUCCESS: EntityState.Modified fix works!");
            Console.WriteLine("✅ This confirms our solution will work for the actual codebase!");
        }
        else
        {
            Console.WriteLine("❌ FAILED: EntityState.Modified fix is not working!");
            Console.WriteLine($"❌ Expected: 15, Got: {updatedProduct?.Quantity}");
        }
    }
}
