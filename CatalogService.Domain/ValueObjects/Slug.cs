using CatalogService.Domain.Errors;
using migApp.Shared.Results;
using System.Text.RegularExpressions;

namespace CatalogService.Domain.ValueObjects;

public sealed partial record Slug
{
    [GeneratedRegex(@"^[a-z0-9]+(?:-[a-z0-9]+)*$", RegexOptions.Compiled)]
    private static partial Regex SlugRegex();
    public static int MaxLength => 100;
    public static int MinLength => 3;


    public string Value { get; }

    private Slug(string value) => Value = value;

    public static Result<Slug> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return SlugErrors.NullOrEmpty();

        value = value.Trim().ToLowerInvariant();

        if (value.Length > MaxLength)
            return SlugErrors.TooLong(MaxLength);

        if (value.Length < MinLength)
            return SlugErrors.TooShort(MinLength);

        if (!SlugRegex().IsMatch(value))
            return SlugErrors.InvalidFormat();

        return new Slug(value);
    }

    public override string ToString() => Value;
    public static implicit operator string(Slug slug) => slug.ToString();
}