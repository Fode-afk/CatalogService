using CatalogService.Domain.Errors;
using migApp.Shared.Results;

namespace CatalogService.Domain.ValueObjects;

public sealed record Description
{
    public const int MaxLength = 5000;

    public string Value { get; }

    private Description(string value) => Value = value;

    public static Result<Description> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return DescriptionErrors.NullOrEmpty();

        value = value.Trim();

        if (value.Length > MaxLength)
            return DescriptionErrors.TooLong(MaxLength);

        return new Description(value);
    }

    public override string ToString() => Value;
    public static implicit operator string(Description description) => description.ToString();
}