using migApp.Shared.Domain.ValueObjects;

namespace CatalogService.Domain.Snapshots;

public sealed class VendorSnapshot(
    Guid VendorId,
    bool IsActive,
    List<Market> Markets,
    DateTimeOffset UpdatedAt,
    long Version)
{
    public Guid VendorId { get; } = VendorId;
    public bool IsActive { get; private set; } = IsActive;
    public List<Market> Markets { get; private set; } = Markets;
    public DateTimeOffset UpdatedAt { get; private set; } = UpdatedAt;
    public long Version { get; private set; } = Version;

    public bool TryApply(bool isActive, DateTimeOffset updatedAt, long version)
    {
        if (version <= Version)
            return false;

        IsActive = isActive;
        UpdatedAt = updatedAt;
        Version = version;

        return true;
    }

    public bool TryApply(List<Market> markets, DateTimeOffset updatedAt, long version)
    {
        if (version <= Version)
            return false;

        Markets = markets;
        UpdatedAt = updatedAt;
        Version = version;

        return true;
    }
}