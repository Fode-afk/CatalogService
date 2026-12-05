using migApp.Shared.Domain.ValueObjects;

namespace CatalogService.Domain.Snapshots;

public sealed record ProductVariantPriceSnapshot(
    Guid PriceId,
    Guid ProductVariantId,
    Market Market);