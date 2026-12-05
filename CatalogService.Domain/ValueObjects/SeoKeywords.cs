using CatalogService.Domain.Errors;
using migApp.Shared.Results;

namespace CatalogService.Domain.ValueObjects;

public sealed record SeoKeywords
{
    public const int MaxLength = 500;

    public string Value { get; }

    private SeoKeywords(string value) => Value = value;

    public static Result<SeoKeywords> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return SeoKeywordsErrors.NullOrEmpty();

        value = NormalizeKeywords(value);

        if (value.Length > MaxLength)
            return SeoKeywordsErrors.TooLong(MaxLength);

        return new SeoKeywords(value);
    }

    private static string NormalizeKeywords(string value)
    {
        var keywords = value
            .Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
            .Select(k => k.ToLowerInvariant())
            .Distinct();

        return string.Join(", ", keywords);
    }

    public override string ToString() => Value;
    public static implicit operator string(SeoKeywords seoKeywords) => seoKeywords.ToString();
}