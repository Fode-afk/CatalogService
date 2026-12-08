using CatalogService.Application.Interfaces.Data;
using CatalogService.Application.Interfaces.Metrics;
using CatalogService.Application.Messaging;
using CatalogService.Domain.Exceptions;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using migApp.Shared.Application.Messaging;

namespace CatalogService.Application.Features.IntegrationEventHandlers.VendorSnapshot;

public sealed record UpdateVendorSnapshotCommand(
    Guid VendorId,
    bool IsActive,
    long Version) : IIntegrationCommand;

public sealed class UpdateVendorSnapshotCommandHandler(
    IAppDbContext context,
    IPublishEndpoint publish,
    ICatalogMetrics metrics,
    TimeProvider timeProvider) : IIntegrationCommandHandler<UpdateVendorSnapshotCommand>
{
    public async Task Handle(UpdateVendorSnapshotCommand request, CancellationToken cancellationToken)
    {
        var snapshot = await context.VendorSnapshots
            .FirstOrDefaultAsync(v => v.VendorId == request.VendorId, cancellationToken);

        if (snapshot == null)
        {
            metrics.RecordSnapshotNotFound("Vendor");
            throw new SnapshotNotFoundException("Vendor", request.VendorId);
        }

        var isActiveChanged = snapshot.IsActive != request.IsActive;

        var applied = snapshot.TryApply(
            request.IsActive,
            timeProvider.GetUtcNow(),
            request.Version);

        if (!applied)
        {
            metrics.RecordSnapshotOutdated(nameof(UpdateVendorSnapshotCommand));
            return;
        }

        if (isActiveChanged)
            await publish.Publish(new SuspendVendorProductsRequested(request.VendorId), cancellationToken);

        await context.SaveChangesAsync(cancellationToken);
    }
}