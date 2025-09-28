using Catalog.Domain.Common;

namespace Catalog.Domain.ValueObjects;



public record Inventory : ValueObject
{
    private Inventory(int quantity, int reorderLevel)
    {
        Quantity = quantity;
        ReorderLevel = reorderLevel;
    }

    public int Quantity { get; init; }
    public int ReorderLevel { get; init; }
    public bool IsInStock => Quantity > 0;
    public bool NeedsReorder => Quantity <= ReorderLevel;

    public static Inventory? Create(int quantity, int reorderLevel = 0)
    {
        if (quantity < 0)
        {
            return null;
        }
        
        if (reorderLevel < 0)
        {
            return null;
        }

        return new Inventory(quantity, reorderLevel);
    }

    public static Inventory Empty() => new(0, 0);

    public Inventory? AddStock(int quantity)
    {
        if (quantity <= 0)
        {
            return null;
        }

        return new Inventory(Quantity + quantity, ReorderLevel);
    }

    public Inventory? RemoveStock(int quantity)
    {
        if (quantity <= 0)
        {
            return null;
        }

        if (quantity > Quantity)
        {
            return null;
        }

        return new Inventory(Quantity - quantity, ReorderLevel);
    }

    public Inventory? UpdateReorderLevel(int newReorderLevel)
    {
        if (newReorderLevel < 0)
        {
            return null;
        }

        return new Inventory(Quantity, newReorderLevel);
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Quantity;
        yield return ReorderLevel;
    }

    public override string ToString()
    {
        return $"Inventory: {Quantity} units (Reorder at: {ReorderLevel})";
    }
}

