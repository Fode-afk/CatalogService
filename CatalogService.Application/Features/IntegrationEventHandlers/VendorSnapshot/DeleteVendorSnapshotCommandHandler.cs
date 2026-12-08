using CatalogService.Application.Features.IntegrationEventHandlers.BrandSnapshot;
using CatalogService.Application.Interfaces.Data;
using CatalogService.Application.Interfaces.Metrics;
using CatalogService.Application.Messaging;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using migApp.Shared.Application.Messaging;

namespace CatalogService.Application.Features.IntegrationEventHandlers.VendorSnapshot;

public sealed record DeleteVendorSnapshotCommand(Guid VendorId, long Version) : IIntegrationCommand;

public sealed class DeleteVendorSnapshotCommandHandler(
    IAppDbContext context,
    IPublishEndpoint publish,
    ICatalogMetrics metrics,
    TimeProvider timeProvider) : IIntegrationCommandHandler<DeleteVendorSnapshotCommand>
{
    public async Task Handle(DeleteVendorSnapshotCommand request, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();

        var snapshot = await context.VendorSnapshots
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(v => v.VendorId == request.VendorId, cancellationToken);

        if (snapshot is null)
        {
            context.VendorSnapshots.Add(
               Domain.Snapshots.VendorSnapshot.CreateTombstone(
                   request.VendorId, now, request.Version));

            await context.SaveChangesAsync(cancellationToken);
            return;
        }

        if (!snapshot.TryMarkDeleted(now, request.Version))
        {
            metrics.RecordSnapshotOutdated(nameof(DeleteBrandSnapshotCommand));
            return;
        }

        await publish.Publish(new DeleteVendorProductsRequested(request.VendorId), cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }
}