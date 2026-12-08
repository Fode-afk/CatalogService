using CatalogService.Application.Interfaces.Data;
using CatalogService.Application.Interfaces.Metrics;
using CatalogService.Application.Messaging;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using migApp.Shared.Application.Messaging;

namespace CatalogService.Application.Features.IntegrationEventHandlers.CategorySnapshot;

public sealed record DeleteCategorySnapshotCommand(Guid CategoryId, long Version) : IIntegrationCommand;

public sealed class DeleteCategorySnapshotCommandHandler(
    IAppDbContext context,
    IPublishEndpoint publish,
    ICatalogMetrics metrics,
    TimeProvider timeProvider) : IIntegrationCommandHandler<DeleteCategorySnapshotCommand>
{
    public async Task Handle(DeleteCategorySnapshotCommand request, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();

        var snapshot = await context.CategorySnapshots
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(c => c.CategoryId == request.CategoryId, cancellationToken);

        if (snapshot is null)
        {
            context.CategorySnapshots.Add(
                Domain.Snapshots.CategorySnapshot.CreateTombstone(request.CategoryId, now, request.Version));

            await context.SaveChangesAsync(cancellationToken);
            return;
        }

        if (!snapshot.TryMarkDeleted(now, request.Version))
        {
            metrics.RecordSnapshotOutdated(nameof(DeleteCategorySnapshotCommand));
            return;
        }

        await publish.Publish(new SuspendCategoryProductsRequested(request.CategoryId), cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }
}