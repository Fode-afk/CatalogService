using CatalogService.Domain.Abstractions;
using CatalogService.Domain.Errors;
using migApp.Shared.Domain.Specifications.Base;
using migApp.Shared.Results;

namespace CatalogService.Domain.Specifications.Common;

internal sealed class TagsLimitSpec<T> : Specification<T>
    where T : ITagsContext
{
    public override Result IsSatisfiedBy(T ctx) =>
        ctx.Tags.Count > Models.Product.MaxTags
            ? ProductErrors.MaxTagsReached(Models.Product.MaxTags)
            : Result.Ok();
}