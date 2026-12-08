using CatalogService.Application.Interfaces.Data;
using CatalogService.Application.Interfaces.Metrics;
using Microsoft.EntityFrameworkCore;
using migApp.Shared.Application.Messaging;

namespace CatalogService.Application.Features.IntegrationEventHandlers.ProductVariantPriceSnapshot;

public sealed record DeleteProductVariantPriceSnapshotCommand(Guid PriceId, long Version) : IIntegrationCommand;

public sealed class DeleteProductVariantPriceSnapshotCommandHandler(
    IAppDbContext context,
    ICatalogMetrics metrics,
    TimeProvider timeProvider) : IIntegrationCommandHandler<DeleteProductVariantPriceSnapshotCommand>
{
    public async Task Handle(DeleteProductVariantPriceSnapshotCommand request, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();

        var snapshot = await context.ProductVariantPriceSnapshots
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(p => p.PriceId == request.PriceId, cancellationToken);

        if (snapshot is null)
        {
            context.ProductVariantPriceSnapshots.Add(
                Domain.Snapshots.ProductVariantPriceSnapshot.CreateTombstone(request.PriceId, now, request.Version));

            await context.SaveChangesAsync(cancellationToken);
            return;
        }

        if (!snapshot.TryMarkDeleted(now, request.Version))
        {
            metrics.RecordSnapshotOutdated(nameof(DeleteProductVariantPriceSnapshotCommand));
            return;
        }

        await context.SaveChangesAsync(cancellationToken);
    }
}