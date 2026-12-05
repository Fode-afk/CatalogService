using CatalogService.Domain.Abstractions;
using CatalogService.Domain.Errors;
using migApp.Shared.Domain.Specifications.Base;
using migApp.Shared.Results;

namespace CatalogService.Domain.Specifications.Common;

internal sealed class CategoryIsActiveSpec<T> : Specification<T>
    where T : ICategoryContext
{
    public override Result IsSatisfiedBy(T ctx) =>
        !ctx.CategoryIsActive
            ? CategorySnapshotErrors.Inactive()
            : Result.Ok();
}