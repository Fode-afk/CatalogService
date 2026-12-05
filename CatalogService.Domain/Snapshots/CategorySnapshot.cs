namespace CatalogService.Domain.Snapshots;

public sealed class CategorySnapshot(
    Guid CategoryId,
    bool IsActive,
    DateTimeOffset UpdatedAt,
    long Version)
{
    public Guid CategoryId { get; } = CategoryId;
    public bool IsActive { get; private set; } = IsActive;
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
}