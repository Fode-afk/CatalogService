using CatalogService.Domain.Errors;
using migApp.Shared.Results;

namespace CatalogService.Domain.ValueObjects;

public sealed record RejectionReason
{
    public const int MaxLength = 5000;

    public string Value { get; }

    private RejectionReason(string value) => Value = value;

    public static Result<RejectionReason> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return RejectionReasonErrors.NullOrEmpty();

        value = value.Trim();

        if (value.Length > MaxLength)
            return RejectionReasonErrors.TooLong(MaxLength);

        return new RejectionReason(value);
    }

    public override string ToString() => Value;
    public static implicit operator string(RejectionReason rejectionReason) => rejectionReason.ToString();
}