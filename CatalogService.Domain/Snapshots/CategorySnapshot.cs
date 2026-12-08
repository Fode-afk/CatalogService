namespace CatalogService.Domain.Snapshots;

public sealed class CategorySnapshot(
    Guid categoryId,
    bool isActive,
    DateTimeOffset updatedAt,
    long version)
{
    public Guid CategoryId { get; } = categoryId;
    public bool IsActive { get; private set; } = isActive;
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

    public static CategorySnapshot CreateTombstone(Guid categoryId, DateTimeOffset at, long version) =>
        new(categoryId, isActive: false, at, version) { IsDeleted = true };
}