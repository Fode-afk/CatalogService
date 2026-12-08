using CatalogService.Application.Interfaces.Data;
using CatalogService.Application.Interfaces.Metrics;
using CatalogService.Application.Messaging;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using migApp.Shared.Application.Messaging;

namespace CatalogService.Application.Features.IntegrationEventHandlers.CategorySnapshot;

public sealed record UpsertCategorySnapshotCommand(
    Guid CategoryId,
    bool IsActive,
    long Version) : IIntegrationCommand;

public sealed class UpsertCategorySnapshotCommandHandler(
    IAppDbContext context,
    IPublishEndpoint publish,
    ICatalogMetrics metrics,
    TimeProvider timeProvider) : IIntegrationCommandHandler<UpsertCategorySnapshotCommand>
{
    public async Task Handle(UpsertCategorySnapshotCommand request, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();

        var snapshot = await context.CategorySnapshots.FirstOrDefaultAsync(b => b.CategoryId == request.CategoryId, cancellationToken);

        if (snapshot is null)
        {
            context.CategorySnapshots.Add(
                new Domain.Snapshots.CategorySnapshot(
                    request.CategoryId,
                    request.IsActive,
                    now,
                    request.Version));

            await context.SaveChangesAsync(cancellationToken);
            return;
        }

        var isActiveChanged = snapshot.IsActive != request.IsActive;

        if (!snapshot.TryApply(request.IsActive, now, request.Version))
        {
            metrics.RecordSnapshotOutdated(nameof(UpsertCategorySnapshotCommand));
            return;
        }

        if (isActiveChanged)
            await publish.Publish(new SuspendCategoryProductsRequested(request.CategoryId), cancellationToken);

        await context.SaveChangesAsync(cancellationToken);
    }
}