using CatalogService.Domain.Abstractions;
using CatalogService.Domain.Errors;
using migApp.Shared.Domain.Specifications.Base;
using migApp.Shared.Results;

namespace CatalogService.Domain.Specifications.Common;

internal sealed class TagsRequiredSpec<T> : Specification<T>
    where T : ITagsContext
{
    public override Result IsSatisfiedBy(T ctx) =>
        ctx.Tags.Count == 0
            ? ProductErrors.TagsRequired()
            : Result.Ok();
}