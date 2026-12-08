using migApp.Shared.Domain.ValueObjects;

namespace CatalogService.Domain.Snapshots;

public sealed class ProductVariantPriceSnapshot(
    Guid priceId,
    Guid productVariantId,
    Market market,
    long version)
{
    public Guid PriceId { get; } = priceId;
    public Guid ProductVariantId { get; } = productVariantId;
    public Market Market { get; } = market;
    public long Version { get; private set; } = version;
    public DateTimeOffset? DeletedAt { get; private set; }
    public bool IsDeleted => DeletedAt is not null;

    public bool TryMarkDeleted(DateTimeOffset at, long version)
    {
        if (version <= Version)
            return false;

        DeletedAt = at;
        Version = version;

        return true;
    }

    public static ProductVariantPriceSnapshot CreateTombstone(Guid priceId, DateTimeOffset at, long version) =>
        new(priceId, Guid.Empty, Market.All.First(), version) { DeletedAt = at };
}