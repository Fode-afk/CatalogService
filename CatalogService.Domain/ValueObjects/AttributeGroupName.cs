using CatalogService.Domain.Errors;
using migApp.Shared.Results;

namespace CatalogService.Domain.ValueObjects;

public sealed record AttributeGroupName
{
    public const int MaxLength = 100;
    public string Value { get; }

    private AttributeGroupName(string value) => Value = value;

    public static Result<AttributeGroupName> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return AttributeGroupNameErrors.NullOrEmpty();

        value = value.Trim();

        if (value.Length > MaxLength)
            return AttributeGroupNameErrors.TooLong(MaxLength);

        return new AttributeGroupName(value);
    }

    public override string ToString() => Value;
    public static implicit operator string(AttributeGroupName attributeGroupName) => attributeGroupName.ToString();
}