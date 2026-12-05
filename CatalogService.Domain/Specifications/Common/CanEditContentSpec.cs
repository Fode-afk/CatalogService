using CatalogService.Domain.Abstractions;
using CatalogService.Domain.Errors;
using migApp.Shared.Domain.Specifications.Base;
using migApp.Shared.Results;

namespace CatalogService.Domain.Specifications.Common;

internal sealed class CanEditContentSpec<T> : Specification<T>
    where T : IProductContext
{
    public override Result IsSatisfiedBy(T ctx) =>
        !ctx.CanEditContent
            ? ProductErrors.CannotEditContent()
            : Result.Ok();
}