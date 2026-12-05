using CatalogService.Domain.Abstractions;
using CatalogService.Domain.Errors;
using migApp.Shared.Domain.Specifications.Base;
using migApp.Shared.Results;

namespace CatalogService.Domain.Specifications.Common;

internal sealed class BrandIsAssignableSpec<T> : Specification<T>
    where T : IBrandContext
{
    public override Result IsSatisfiedBy(T ctx) =>
        !ctx.BrandIsAssignable
            ? BrandSnapshotErrors.Inactive()
            : Result.Ok();
}