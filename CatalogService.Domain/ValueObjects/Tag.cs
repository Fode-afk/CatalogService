using migApp.Shared.Results;
using CatalogService.Domain.Errors;

namespace CatalogService.Domain.ValueObjects;

public sealed class Tag
{
    public const int MaxLength = 50;
    
    public string Value { get; }

    private Tag(string value) => Value = value;

    public static Result<Tag> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return TagErrors.Empty();

        value = value.Trim();

        if (value.Length > MaxLength)
            return TagErrors.TooLong(MaxLength);

        return new Tag(value);
    }

    public override string ToString() => Value;
    public static implicit operator string(Tag tag) => tag.ToString();
}
