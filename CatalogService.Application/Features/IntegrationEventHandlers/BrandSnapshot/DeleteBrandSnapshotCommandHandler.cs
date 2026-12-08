using CatalogService.Application.Interfaces.Data;
using CatalogService.Application.Interfaces.Metrics;
using CatalogService.Application.Messaging;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using migApp.Shared.Application.Messaging;

namespace CatalogService.Application.Features.IntegrationEventHandlers.BrandSnapshot;

public sealed record DeleteBrandSnapshotCommand(Guid BrandId, long Version) : IIntegrationCommand;

public sealed class DeleteBrandSnapshotCommandHandler(
    IAppDbContext context,
    IPublishEndpoint publish,
    ICatalogMetrics metrics,
    TimeProvider timeProvider) : IIntegrationCommandHandler<DeleteBrandSnapshotCommand>
{
    public async Task Handle(DeleteBrandSnapshotCommand request, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();

        var snapshot = await context.BrandSnapshots
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(b => b.BrandId == request.BrandId, cancellationToken);

        if (snapshot is null)
        {
            context.BrandSnapshots.Add(
                Domain.Snapshots.BrandSnapshot.CreateTombstone(request.BrandId, now, request.Version));

            await context.SaveChangesAsync(cancellationToken);
            return;
        }

        if (!snapshot.TryMarkDeleted(now, request.Version))
        {
            metrics.RecordSnapshotOutdated(nameof(DeleteBrandSnapshotCommand));
            return;
        }

        await publish.Publish(new SuspendBrandProductsRequested(request.BrandId), cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }
}