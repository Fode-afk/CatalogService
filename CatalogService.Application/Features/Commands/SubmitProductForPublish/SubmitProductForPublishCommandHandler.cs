using CatalogService.Application.Dtos;
using CatalogService.Application.Interfaces.Data;
using CatalogService.Domain.Contexts;
using CatalogService.Domain.Errors;
using CatalogService.Domain.Specifications.Common;
using Microsoft.EntityFrameworkCore;
using migApp.Shared.Application.Messaging;
using migApp.Shared.Results;

namespace CatalogService.Application.Features.Commands.SubmitProductForPublish;

public sealed class SubmitProductForPublishCommandHandler(
    IAppDbContext context,
    TimeProvider timeProvider) : ICommandHandler<SubmitProductForPublishCommand, ProductWriteAck>
{
    public async Task<Result<ProductWriteAck>> Handle(SubmitProductForPublishCommand request, CancellationToken cancellationToken)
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

        var categorySnapshot = await context.CategorySnapshots
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.CategoryId == product.CategoryId, cancellationToken);
        if (categorySnapshot == null)
            return CategorySnapshotErrors.NotFound();

        var brandSnapshot = await context.BrandSnapshots
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.BrandId == product.BrandId, cancellationToken);
        if (brandSnapshot == null)
            return BrandSnapshotErrors.NotFound();

        var variationSnapshots = await context.ProductVariantSnapshots
            .AsNoTracking()
            .Where(v => v.ProductId == product.Id)
            .ToListAsync(cancellationToken);
        if (variationSnapshots.Count == 0)
            return ProductErrors.NoVariations();

        var variantIds = variationSnapshots.Select(v => v.ProductVariantId).ToList();
        var productMarkets = product.Markets.ToList();

        var pricedPairs = await context.ProductVariantPriceSnapshots
            .AsNoTracking()
            .Where(p =>
                variantIds.Contains(p.ProductVariantId) &&
                productMarkets.Contains(p.Market))
            .Select(p => new { p.ProductVariantId, p.Market })
            .ToListAsync(cancellationToken);

        var pricedByVariant = pricedPairs
            .GroupBy(p => p.ProductVariantId)
            .ToDictionary(g => g.Key, g => g.Select(x => x.Market).ToHashSet());

        var missing = variantIds
            .Select(id => new
            {
                VariantId = id,
                Markets = productMarkets
                    .Where(m => !pricedByVariant.TryGetValue(id, out var set) || !set.Contains(m))
                    .ToList()
            })
            .Where(x => x.Markets.Count > 0)
            .ToList();

        var ctx = new ProductSubmitForPublishContext(
            vendorSnapshot.IsActive,
            categorySnapshot.IsActive,
            brandSnapshot.IsAssignable,
            product.CanEditContent,
            AllVariantsPricedInAllMarkets: missing.Count == 0,
            product.Attributes,
            product.Tags,
            product.Markets,
            variationSnapshots);

        var result = product.SubmitForPublish(
            ctx,
            timeProvider.GetUtcNow());
        if (result.IsFailure)
            return result.Error;

        await context.SaveChangesAsync(cancellationToken);

        return new ProductWriteAck(product.Id, product.Version);
    }
}
