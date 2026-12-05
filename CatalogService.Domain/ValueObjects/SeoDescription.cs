using CatalogService.Domain.Errors;
using migApp.Shared.Results;
using System.Text.RegularExpressions;

namespace CatalogService.Domain.ValueObjects;

public sealed partial record SeoDescription
{
    public const int MaxLength = 250;

    public string Value { get; }

    private SeoDescription(string value) => Value = value;

    public static Result<SeoDescription> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return SeoDescriptionErrors.NullOrEmpty();

        value = value.Trim();
        value = NormalizeRegex().Replace(value, " ");

        if (value.Length > MaxLength)
            return SeoDescriptionErrors.TooLong(MaxLength);

        return new SeoDescription(value);
    }

    [GeneratedRegex(@"\s+")]
    private static partial Regex NormalizeRegex();

    public override string ToString() => Value;
    public static implicit operator string(SeoDescription seoDescription) => seoDescription.ToString();
}