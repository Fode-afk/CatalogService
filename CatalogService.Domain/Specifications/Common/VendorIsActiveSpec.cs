using CatalogService.Domain.Abstractions;
using CatalogService.Domain.Errors;
using migApp.Shared.Domain.Specifications.Base;
using migApp.Shared.Results;

namespace CatalogService.Domain.Specifications.Common;

internal sealed class VendorIsActiveSpec<T> : Specification<T>
    where T : IVendorContext
{
    public override Result IsSatisfiedBy(T ctx) =>
        !ctx.VendorIsActive
            ? VendorSnapshotErrors.CannotModify()
            : Result.Ok();
}