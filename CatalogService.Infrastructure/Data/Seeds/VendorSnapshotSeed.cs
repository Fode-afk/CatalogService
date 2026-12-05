using CatalogService.Domain.Snapshots;
using migApp.Shared.Domain.ValueObjects;

namespace CatalogService.Infrastructure.Data.Seeds;

internal static class VendorSnapshotSeed
{
    public static readonly List<VendorSnapshot> Data =
    [
        // =========================
        // ACTIVE + VERIFIED
        // =========================

        new(
            Guid.Parse("a1000000-0000-0000-0000-000000000001"),
            true,
            [Market.BY],
            DateTimeOffset.UtcNow.AddDays(-60),
            1
        ),

        new(
            Guid.Parse("a1000000-0000-0000-0000-000000000002"),
            true,
            [Market.DE],
            DateTimeOffset.UtcNow.AddDays(-12),
            2
        ),

        // =========================
        // ACTIVE BUT NOT VERIFIED
        // =========================

        new(
            Guid.Parse("b2000000-0000-0000-0000-000000000001"),
            false,
            [Market.BY],
            DateTimeOffset.UtcNow.AddDays(-20),
            1
        ),

        new(
            Guid.Parse("b2000000-0000-0000-0000-000000000002"),
            false,
            [Market.BY],
            DateTimeOffset.UtcNow.AddDays(-3),
            3
        ),

        // =========================
        // BLOCKED / INACTIVE
        // =========================

        new(
            Guid.Parse("c3000000-0000-0000-0000-000000000001"),
            false,
            [Market.BY],
            DateTimeOffset.UtcNow.AddDays(-100),
            5
        ),

        new(
            Guid.Parse("c3000000-0000-0000-0000-000000000002"),
            false,
            [Market.BY],
            DateTimeOffset.UtcNow.AddDays(-45),
            2
        ),

        // =========================
        // PENDING / MODERATION
        // =========================

        new(
            Guid.Parse("d4000000-0000-0000-0000-000000000001"),
            false,
            [Market.US],
            DateTimeOffset.UtcNow.AddHours(-12),
            1
        ),

        new(
            Guid.Parse("d4000000-0000-0000-0000-000000000002"),
            false,
            [Market.US],
            DateTimeOffset.UtcNow.AddHours(-1),
            4
        )
    ];
}