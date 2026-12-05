using CatalogService.Domain.Errors;
using migApp.Shared.Results;

namespace CatalogService.Domain.ValueObjects;

public sealed record AttributeName
{
    public const int MaxLength = 100;

    public string Value { get; }

    private AttributeName(string value) => Value = value;

    public static Result<AttributeName> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return AttributeNameErrors.NullOrEmpty();

        value = value.Trim();

        if (value.Length > MaxLength)
            return AttributeNameErrors.TooLong(MaxLength);

        return new AttributeName(value);
    }

    public override string ToString() => Value;
    public static implicit operator string(AttributeName attributeName) => attributeName.ToString();
}