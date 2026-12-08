using CatalogService.Application.Dtos;
using CatalogService.Application.Interfaces.Data;
using CatalogService.Domain.Contexts;
using CatalogService.Domain.Errors;
using CatalogService.Domain.Specifications.Common;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using migApp.Shared.Application.Messaging;
using migApp.Shared.Results;

namespace CatalogService.Application.Features.Commands.UpdateProductInfo;

public sealed class UpdateProductInfoCommandHandler(
    IAppDbContext context,
    TimeProvider timeProvider) : ICommandHandler<UpdateProductInfoCommand, ProductWriteAck>
{
    public async Task<Result<ProductWriteAck>> Handle(UpdateProductInfoCommand request, CancellationToken cancellationToken)
    {
        var buildResult = ProductUpdateInfoDataBuilder.Build(request);
        if (buildResult.IsFailure)
            return buildResult.Error;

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
            .FirstOrDefaultAsync(v => v.CategoryId == request.CategoryId, cancellationToken);
        if (categorySnapshot is null)
            return CategorySnapshotErrors.NotFound();

        var brandSnapshot = await context.BrandSnapshots
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.BrandId == request.BrandId, cancellationToken);
        if (brandSnapshot is null)
            return BrandSnapshotErrors.NotFound();

        var ctx = new ProductUpdateInfoContext(
            vendorSnapshot.IsActive,
            product.CanEditContent,
            categorySnapshot.IsActive,
            brandSnapshot.IsAssignable);

        var result = product.UpdateInfo(
            ctx,
            buildResult.Value,
            request.CategoryId,
            request.BrandId,
            timeProvider.GetUtcNow());
        if (result.IsFailure)
            return result.Error;

        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
        {
            return SlugErrors.NotUnique();
        }

        return new ProductWriteAck(product.Id, product.Version);
    }
}