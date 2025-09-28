using Catalog.Domain.Common;

namespace Catalog.Domain.ValueObjects;



public record Sku : ValueObject
{
    private const int MaxLength = 50;
    
    private Sku(string value) => Value = value;
    
    public string Value { get; init; }
    
    public static Sku? Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }
        
        if (value.Length > MaxLength)
        {
            return null;
        }

        if (!System.Text.RegularExpressions.Regex.IsMatch(value, @"^[A-Za-z0-9\-]+$"))
        {
            return null;
        }
        
        return new Sku(value.ToUpperInvariant());
    }
    
    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }
    
    public override string ToString()
    {
        return Value;
    }
    
    public static implicit operator string(Sku sku) => sku.Value;
}
