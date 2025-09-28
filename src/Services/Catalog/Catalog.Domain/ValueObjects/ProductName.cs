using Catalog.Domain.Common;

namespace Catalog.Domain.ValueObjects;



public record ProductName : ValueObject
{
    private const int MaxLength = 200;
    private const int MinLength = 2;
    
    private ProductName(string value) => Value = value;
    
    public string Value { get; init; }

    public static ProductName? Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        if (value.Length > MaxLength)
        {
            return null;
        }

        if (value.Length < MinLength)
        {
            return null;
        }

        return new ProductName(value.Trim());
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString()
    {
        return Value;
    }

    public static implicit operator string(ProductName productName) => productName.Value;
}

