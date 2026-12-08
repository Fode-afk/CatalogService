using CatalogService.Application.Interfaces.Data;
using CatalogService.Application.Interfaces.Metrics;
using CatalogService.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;
using migApp.Shared.Application.Messaging;

namespace CatalogService.Application.Features.IntegrationEventHandlers.ProductVariantSnapshot;

public sealed record UpdateProductVariantSnapshotCommand(
    Guid ProductVariantId,
    bool HasMainImage,
    long Version) : IIntegrationCommand;

public sealed class UpdateProductVariantSnapshotCommandHandler(
    IAppDbContext context,
    ICatalogMetrics metrics,
    TimeProvider timeProvider) : IIntegrationCommandHandler<UpdateProductVariantSnapshotCommand>
{
    public async Task Handle(UpdateProductVariantSnapshotCommand request, CancellationToken cancellationToken)
    {
        var snapshot = await context.ProductVariantSnapshots
            .FirstOrDefaultAsync(v => v.ProductVariantId == request.ProductVariantId, cancellationToken);

        if (snapshot == null)
        {
            metrics.RecordSnapshotNotFound("ProductVariant");
            throw new SnapshotNotFoundException("ProductVariant", request.ProductVariantId);
        }

        var applied = snapshot.TryApply(
            request.HasMainImage,
            timeProvider.GetUtcNow(),
            request.Version);

        if (!applied)
        {
            metrics.RecordSnapshotOutdated(nameof(UpdateProductVariantSnapshotCommand));
            return;
        }

        await context.SaveChangesAsync(cancellationToken);
    }
}