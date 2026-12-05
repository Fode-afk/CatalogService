using CatalogService.Domain.Errors;
using migApp.Shared.Results;
using System.Text.RegularExpressions;

namespace CatalogService.Domain.ValueObjects;

public sealed partial record SeoTitle
{
    public const int MaxLength = 100;

    public string Value { get; }

    private SeoTitle(string value) => Value = value;

    public static Result<SeoTitle> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return SeoTitleErrors.NullOrEmpty();

        value = value.Trim();
        value = NormalizeRegex().Replace(value, " ");

        if (value.Length > MaxLength)
            return SeoTitleErrors.TooLong(MaxLength);

        return new SeoTitle(value);
    }

    [GeneratedRegex(@"\s+")]
    private static partial Regex NormalizeRegex();

    public override string ToString() => Value;
    public static implicit operator string(SeoTitle seoTitle) => seoTitle.ToString();
}