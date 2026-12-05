using CatalogService.Domain.Snapshots;

namespace CatalogService.Infrastructure.Data.Seeds;

internal static class BrandSnapshotSeed
{
    public static readonly List<BrandSnapshot> Data =
    [
        // =========================
        // ACTIVE BRANDS
        // =========================

        new(
            Guid.Parse("10000000-0000-0000-0000-000000000001"),
            isAssignable: true,
            DateTimeOffset.UtcNow.AddDays(-30),
            1),

        // =========================
        // INACTIVE BRANDS
        // =========================

        new(
            Guid.Parse("20000000-0000-0000-0000-000000000001"),
            isAssignable: false,
            DateTimeOffset.UtcNow.AddDays(-5),
            1)
    ];
}
