namespace CatalogService.Domain.Snapshots;

public sealed class ProductVariantSnapshot(
    Guid ProductVariantId,
    Guid ProductId,
    bool HasMainImage,
    DateTimeOffset UpdatedAt,
    long Version)
{
    public Guid ProductVariantId { get; } = ProductVariantId;
    public Guid ProductId { get; } = ProductId;
    public bool HasMainImage { get; private set; } = HasMainImage;
    public DateTimeOffset UpdatedAt { get; private set; } = UpdatedAt;
    public long Version { get; private set; } = Version;

    public bool TryApply(bool hasMainImage, DateTimeOffset updatedAt, long version)
    {
        if (version <= Version)
            return false;

        HasMainImage = hasMainImage;
        UpdatedAt = updatedAt;
        Version = version;

        return true;
    }
}