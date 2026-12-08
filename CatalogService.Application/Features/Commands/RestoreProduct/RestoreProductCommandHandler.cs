using CatalogService.Application.Dtos;
using CatalogService.Application.Interfaces.Data;
using CatalogService.Application.Interfaces.Metrics;
using CatalogService.Domain.Contexts;
using CatalogService.Domain.Errors;
using CatalogService.Domain.Specifications.Common;
using Microsoft.EntityFrameworkCore;
using migApp.Shared.Application.Messaging;
using migApp.Shared.Results;

namespace CatalogService.Application.Features.Commands.RestoreProduct;

public sealed class RestoreProductCommandHandler(
    IAppDbContext context,
    ICatalogMetrics metrics,
    TimeProvider timeProvider) : ICommandHandler<RestoreProductCommand, ProductWriteAck>
{
    public async Task<Result<ProductWriteAck>> Handle(RestoreProductCommand request, CancellationToken cancellationToken)
    {
        var product = await context.Products
            .FirstOrDefaultAsync(c => c.Id == request.ProductId, cancellationToken);
        if (product == null)
            return ProductErrors.NotFound();

        var ownershipCtx = new ProductVendorOwnershipContext(
            request.VendorId,
            product.VendorId);

        var ownershipResult = ProductBelongsToVendorSpec.Instance.IsSatisfiedBy(ownershipCtx);
        if (ownershipResult.IsFailure)
            return ownershipResult.Error;

        var vendorSnapshot = await context.VendorSnapshots
            .AsNoTracking()
            .FirstOrDefaultAsync(v => v.VendorId == request.VendorId, cancellationToken);
        if (vendorSnapshot == null)
            return VendorSnapshotErrors.NotFound();

        var ctx = new ProductRestoreContext(vendorSnapshot.IsActive);

        var result = product.Restore(ctx, timeProvider.GetUtcNow());
        if (result.IsFailure)
            return result.Error;

        await context.SaveChangesAsync(cancellationToken);

        metrics.RecordProductRestored();

        return new ProductWriteAck(product.Id, product.Version);
    }
}
