using CatalogService.Application.Dtos;
using CatalogService.Application.Interfaces.Data;
using CatalogService.Domain.Contexts;
using CatalogService.Domain.Errors;
using CatalogService.Domain.Specifications.Common;
using Microsoft.EntityFrameworkCore;
using migApp.Shared.Application.Messaging;
using migApp.Shared.Results;

namespace CatalogService.Application.Features.Commands.SetProductMarkets;

public sealed class SetProductMarketsCommandHandler(
    IAppDbContext context,
    TimeProvider timeProvider) : ICommandHandler<SetProductMarketsCommand, ProductWriteAck>
{
    public async Task<Result<ProductWriteAck>> Handle(SetProductMarketsCommand request, CancellationToken cancellationToken)
    {
        var buildResult = ProductMarketsSetDataBuilder.Build(request);
        if (buildResult.IsFailure)
            return buildResult.Error;

        var product = await context.Products
           .FirstOrDefaultAsync(p => p.Id == request.ProductId, cancellationToken);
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

        var ctx = new ProductSetMarketsContext(
            vendorSnapshot.IsActive,
            product.CanEditOperationalData,
            buildResult.Value,
            vendorSnapshot.Markets);

        var result = product.SetMarkets(ctx, timeProvider.GetUtcNow());
        if (result.IsFailure)
            return result.Error;

        await context.SaveChangesAsync(cancellationToken);

        return new ProductWriteAck(product.Id, product.Version);
    }
}
