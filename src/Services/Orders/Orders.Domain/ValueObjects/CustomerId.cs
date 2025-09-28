using Orders.Domain.Common;

namespace Orders.Domain.ValueObjects;



public record CustomerId : ValueObject
{
    private const int MaxLength = 100;
    
    private CustomerId(string value) => Value = value;
    
    public string Value { get; init; }

    public static CustomerId? Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        if (value.Length > MaxLength)
        {
            return null;
        }

        return new CustomerId(value.Trim());
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString()
    {
        return Value;
    }

    public static implicit operator string(CustomerId customerId) => customerId.Value;
}

