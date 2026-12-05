using CatalogService.Domain.Errors;
using migApp.Shared.Results;

namespace CatalogService.Domain.ValueObjects;

public sealed record ProductName
{
    public const int MaxLength = 100;
    public const int MinLength = 3;

    public string Value { get; }

    private ProductName(string value) => Value = value;

    public static Result<ProductName> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return ProductNameErrors.NullOrEmpty();

        value = value.Trim();

        if (value.Length > MaxLength)
            return ProductNameErrors.TooLong(MaxLength);

        if (value.Length < MinLength)
            return ProductNameErrors.TooShort(MinLength);

        return new ProductName(value);
    }

    public override string ToString() => Value;
    public static implicit operator string(ProductName name) => name.ToString();
}