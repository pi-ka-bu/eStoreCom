using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Text.Json;

class Program
{
    static async Task Main()
    {
        var client = new HttpClient();
        client.BaseAddress = new Uri("https://localhost:7001");

        try
        {
            // Test 1: Get all products
            Console.WriteLine("=== Test 1: Getting all products ===");
            var response = await client.GetAsync("/api/v1/Products");
            Console.WriteLine($"Status: {response.StatusCode}");
            var content = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Content: {content}");
            Console.WriteLine();

            // Test 2: Create a test product
            Console.WriteLine("=== Test 2: Creating a test product ===");
            var product = new
            {
                name = "Test Product",
                description = "Test Description",
                price = 19.99,
                sku = "TEST-001",
                initialQuantity = 5,
                reorderLevel = 2
            };

            var createResponse = await client.PostAsJsonAsync("/api/v1/Products", product);
            Console.WriteLine($"Status: {createResponse.StatusCode}");
            var createContent = await createResponse.Content.ReadAsStringAsync();
            Console.WriteLine($"Content: {createContent}");
            Console.WriteLine();

            // Test 3: Get the product by ID
            Console.WriteLine("=== Test 3: Getting product by ID ===");
            var getResponse = await client.GetAsync("/api/v1/Products/1");
            Console.WriteLine($"Status: {getResponse.StatusCode}");
            var getContent = await getResponse.Content.ReadAsStringAsync();
            Console.WriteLine($"Content: {getContent}");
            Console.WriteLine();

            // Test 4: Add stock to the product
            Console.WriteLine("=== Test 4: Adding stock to product ===");
            var stockRequest = new
            {
                quantity = 10,
                reason = "Test adding stock"
            };

            var addStockResponse = await client.PostAsJsonAsync("/api/v1/Products/1/stock/add", stockRequest);
            Console.WriteLine($"Status: {addStockResponse.StatusCode}");
            var addStockContent = await addStockResponse.Content.ReadAsStringAsync();
            Console.WriteLine($"Content: {addStockContent}");
            Console.WriteLine();

            // Test 5: Get the product again to verify stock update
            Console.WriteLine("=== Test 5: Verifying stock update ===");
            var verifyResponse = await client.GetAsync("/api/v1/Products/1");
            Console.WriteLine($"Status: {verifyResponse.StatusCode}");
            var verifyContent = await verifyResponse.Content.ReadAsStringAsync();
            Console.WriteLine($"Content: {verifyContent}");

            Console.WriteLine("\n=== All tests completed ===");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}
