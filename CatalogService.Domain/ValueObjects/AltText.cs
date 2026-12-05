using CatalogService.Domain.Errors;
using migApp.Shared.Results;

namespace CatalogService.Domain.ValueObjects;

public sealed record AltText
{
    public const int MaxLength = 200;

    public string Value { get; }

    private AltText(string value) => Value = value;

    public static Result<AltText> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return AltTextErrors.NullOrEmpty();

        value = value.Trim();

        if (value.Length > MaxLength)
            return AltTextErrors.TooLong(MaxLength);

        return new AltText(value);
    }

    public override string ToString() => Value;
    public static implicit operator string(AltText altText) => altText.Value;
}