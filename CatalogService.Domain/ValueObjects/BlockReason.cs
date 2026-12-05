using CatalogService.Domain.Errors;
using migApp.Shared.Results;

namespace CatalogService.Domain.ValueObjects;

public sealed record BlockReason
{
    public const int MaxLength = 5000;

    public string Value { get; }

    private BlockReason(string value) => Value = value;

    public static Result<BlockReason> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return BlockReasonErrors.NullOrEmpty();

        value = value.Trim();

        if (value.Length > MaxLength)
            return BlockReasonErrors.TooLong(MaxLength);

        return new BlockReason(value);
    }

    public override string ToString() => Value;
    public static implicit operator string(BlockReason blockReason) => blockReason.ToString();
}