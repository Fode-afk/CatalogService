using CatalogService.Application.Interfaces.Data;
using CatalogService.Application.Interfaces.Metrics;
using CatalogService.Application.Logging;
using CatalogService.Domain.Contexts;
using CatalogService.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using migApp.Shared.Application.Messaging;

namespace CatalogService.Application.Features.IntegrationEventHandlers.ProductVariantSnapshot;

public sealed record DeleteProductVariantSnapshotCommand(Guid ProductVariantId, long Version) : IIntegrationCommand;

public sealed class DeleteProductVariantSnapshotCommandHandler(
    IAppDbContext context,
    ICatalogMetrics metrics,
    ILogger<DeleteProductVariantSnapshotCommandHandler> logger,
    TimeProvider timeProvider) : IIntegrationCommandHandler<DeleteProductVariantSnapshotCommand>
{
    public async Task Handle(DeleteProductVariantSnapshotCommand request, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();

        var snapshot = await context.ProductVariantSnapshots
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(v => v.ProductVariantId == request.ProductVariantId, cancellationToken);

        if (snapshot is null)
        {
            context.ProductVariantSnapshots.Add(
                Domain.Snapshots.ProductVariantSnapshot.CreateTombstone(
                    request.ProductVariantId, now, request.Version));

            await context.SaveChangesAsync(cancellationToken);
            return;
        }

        if (!snapshot.TryMarkDeleted(now, request.Version))
        {
            metrics.RecordSnapshotOutdated(nameof(DeleteProductVariantSnapshotCommand));
            return;
        }

        var product = await context.Products
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(p => p.Id == snapshot.ProductId, cancellationToken);

        if (product is null || product.IsDeleted)
        {
            context.ProductVariantSnapshots.Add(
                Domain.Snapshots.ProductVariantSnapshot.CreateTombstone(
                    request.ProductVariantId, now, request.Version));

            await context.SaveChangesAsync(cancellationToken);
            return;
        }

        var vendorSnapshot = await context.VendorSnapshots
            .AsNoTracking()
            .FirstOrDefaultAsync(v => v.VendorId == product.VendorId, cancellationToken);

        if (vendorSnapshot == null)
        {
            metrics.RecordSnapshotNotFound("Vendor");
            throw new SnapshotNotFoundException("Vendor", product.VendorId);
        }

        var ctx = new ProductRemoveVariantFromAttributesContext(
            vendorSnapshot.IsActive,
            product.CanEditContent);

        var result = product.RemoveVariantFromAttributes(
            ctx,
            request.ProductVariantId,
            now);
        if (result.IsFailure)
            logger.RemoveVariantFromAttributesFailed(
                request.ProductVariantId, snapshot.ProductId, result.Error.Message);

        await context.SaveChangesAsync(cancellationToken);
    }
}