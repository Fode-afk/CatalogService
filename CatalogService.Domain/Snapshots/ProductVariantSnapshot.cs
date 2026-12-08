namespace CatalogService.Domain.Snapshots;

public sealed class ProductVariantSnapshot(
    Guid productVariantId,
    Guid productId,
    bool hasMainImage,
    DateTimeOffset updatedAt,
    long version)
{
    public Guid ProductVariantId { get; } = productVariantId;
    public Guid ProductId { get; } = productId;
    public bool HasMainImage { get; private set; } = hasMainImage;
    public DateTimeOffset UpdatedAt { get; private set; } = updatedAt;
    public long Version { get; private set; } = version;
    public bool IsDeleted { get; private set; } = false;

    public bool TryApply(bool hasMainImage, DateTimeOffset updatedAt, long version)
    {
        if (IsDeleted || version <= Version)
            return false;

        HasMainImage = hasMainImage;
        UpdatedAt = updatedAt;
        Version = version;

        return true;
    }

    public bool TryMarkDeleted(DateTimeOffset at, long version)
    {
        if (version <= Version)
            return false;

        IsDeleted = true;
        HasMainImage = false;
        UpdatedAt = at;
        Version = version;

        return true;
    }

    public static ProductVariantSnapshot CreateTombstone(Guid productVariantId, DateTimeOffset at, long version) =>
        new(productVariantId, Guid.Empty, hasMainImage: false, at, version) { IsDeleted = true };
}