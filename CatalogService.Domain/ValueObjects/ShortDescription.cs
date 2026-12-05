using CatalogService.Domain.Errors;
using migApp.Shared.Results;

namespace CatalogService.Domain.ValueObjects;

public sealed record ShortDescription
{
    public const int MaxLength = 500;

    public string Value { get; }

    private ShortDescription(string value) => Value = value;

    public static Result<ShortDescription> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return ShortDescriptionErrors.NullOrEmpty();

        value = value.Trim();

        if (value.Length > MaxLength)
            return ShortDescriptionErrors.TooLong(MaxLength);

        return new ShortDescription(value);
    }
        
    public override string ToString() => Value;
    public static implicit operator string(ShortDescription description) => description.ToString();
}