namespace CatalogService.Domain.Snapshots;

public sealed class BrandSnapshot(
    Guid brandId, 
    bool isAssignable,
    DateTimeOffset updatedAt,
    long version)
{
    public Guid BrandId { get; } = brandId;
    public bool IsAssignable { get; private set; } = isAssignable;
    public DateTimeOffset UpdatedAt { get; private set; } = updatedAt;
    public long Version { get; private set; } = version;

    public bool TryApply(bool isAssignable, DateTimeOffset updatedAt, long version)
    {
        if (version <= Version)
            return false;

        IsAssignable = isAssignable;
        UpdatedAt = updatedAt;
        Version = version;

        return true;
    }
}