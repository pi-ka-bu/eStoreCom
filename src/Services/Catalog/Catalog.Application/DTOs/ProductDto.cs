namespace Catalog.Application.DTOs;

public class ProductDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public string Currency { get; set; } = "USD";
    public string Sku { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public int Quantity { get; set; }
    public int ReorderLevel { get; set; }
    public bool IsInStock { get; set; }
    public bool NeedsReorder { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class CreateProductDto
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public string Sku { get; set; } = string.Empty;
    public int InitialQuantity { get; set; } = 0;
    public int ReorderLevel { get; set; } = 0;
}

public class UpdateProductDto
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
}

public class ProductSearchDto
{
    public string? SearchTerm { get; set; }
    public bool? IsActive { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public bool? InStockOnly { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}

public class InventoryDto
{
    public int Quantity { get; set; }
    public int ReorderLevel { get; set; }
    public bool IsInStock { get; set; }
    public bool NeedsReorder { get; set; }
}

public class StockAdjustmentDto
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public string? Reason { get; set; }
}

