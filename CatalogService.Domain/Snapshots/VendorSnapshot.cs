using migApp.Shared.Domain.ValueObjects;

namespace CatalogService.Domain.Snapshots;

public sealed class VendorSnapshot(
    Guid vendorId,
    bool isActive,
    List<Market> markets,
    DateTimeOffset updatedAt,
    long version)
{
    public Guid VendorId { get; } = vendorId;
    public bool IsActive { get; private set; } = isActive;
    public List<Market> Markets { get; private set; } = markets;
    public DateTimeOffset UpdatedAt { get; private set; } = updatedAt;
    public long Version { get; private set; } = version;
    public bool IsDeleted { get; private set; } = false;

    public bool TryApply(bool isActive, DateTimeOffset updatedAt, long version)
    {
        if (IsDeleted || version <= Version)
            return false;

        IsActive = isActive;
        UpdatedAt = updatedAt;
        Version = version;

        return true;
    }

    public bool TryApply(List<Market> markets, DateTimeOffset updatedAt, long version)
    {
        if (IsDeleted || version <= Version)
            return false;

        Markets = markets;
        UpdatedAt = updatedAt;
        Version = version;

        return true;
    }

    public bool TryMarkDeleted(DateTimeOffset at, long version)
    {
        if (version <= Version)
            return false;

        IsDeleted = true;
        IsActive = false;
        UpdatedAt = at;
        Version = version;

        return true;
    }

    public static VendorSnapshot CreateTombstone(Guid vendorId, DateTimeOffset at, long version) =>
        new(vendorId, isActive: false, [], at, version) { IsDeleted = true };
}