using CatalogService.Application.Interfaces.Data;
using CatalogService.Application.Interfaces.Metrics;
using CatalogService.Application.Messaging;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using migApp.Shared.Application.Messaging;

namespace CatalogService.Application.Features.IntegrationEventHandlers.BrandSnapshot;

public sealed record UpsertBrandSnapshotCommand(
    Guid BrandId,
    bool IsAssignable,
    long Version) : IIntegrationCommand;

public sealed class UpsertBrandSnapshotCommandHandler(
    IAppDbContext context,
    IPublishEndpoint publish,
    ICatalogMetrics metrics,
    TimeProvider timeProvider) : IIntegrationCommandHandler<UpsertBrandSnapshotCommand>
{
    public async Task Handle(UpsertBrandSnapshotCommand request, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();

        var snapshot = await context.BrandSnapshots.FirstOrDefaultAsync(b => b.BrandId == request.BrandId, cancellationToken);

        if (snapshot is null)
        {
            context.BrandSnapshots.Add(
                new Domain.Snapshots.BrandSnapshot(
                    request.BrandId, 
                    request.IsAssignable,
                    now, 
                    request.Version));

            await context.SaveChangesAsync(cancellationToken);
            return;
        }

        var isAssignableChanged = snapshot.IsAssignable != request.IsAssignable;

        if (!snapshot.TryApply(request.IsAssignable, now, request.Version))
        {
            metrics.RecordSnapshotOutdated(nameof(UpsertBrandSnapshotCommand));
            return;
        }

        if (isAssignableChanged)
            await publish.Publish(new SuspendBrandProductsRequested(request.BrandId), cancellationToken);

        await context.SaveChangesAsync(cancellationToken);
    }
}