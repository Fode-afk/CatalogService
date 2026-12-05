using CatalogService.Domain.Errors;
using migApp.Shared.Results;

namespace CatalogService.Domain.ValueObjects;

public sealed record AttributeValue
{
    public const int MaxLength = 500;

    public string Value { get; }

    private AttributeValue(string value) => Value = value;

    public static Result<AttributeValue> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return AttributeValueErrors.NullOrEmpty();

        value = value.Trim();

        if (value.Length > MaxLength)
            return AttributeValueErrors.TooLong(MaxLength);

        return new AttributeValue(value);
    }

    public override string ToString() => Value;
    public static implicit operator string(AttributeValue attributeValue) => attributeValue.ToString();
}