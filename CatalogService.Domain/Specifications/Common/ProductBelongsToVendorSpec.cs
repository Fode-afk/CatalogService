using CatalogService.Domain.Contexts;
using CatalogService.Domain.Errors;
using migApp.Shared.Domain.Specifications.Base;
using migApp.Shared.Results;

namespace CatalogService.Domain.Specifications.Common;

public sealed class ProductBelongsToVendorSpec : Specification<ProductVendorOwnershipContext>
{
    public static readonly ProductBelongsToVendorSpec Instance = new();

    public override Result IsSatisfiedBy(ProductVendorOwnershipContext ctx) =>
        ctx.RequestVendorId != ctx.ProductVendorId
            ? ProductErrors.VendorMismatch()
            : Result.Ok();
}