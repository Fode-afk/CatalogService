using CatalogService.Domain.Abstractions;
using CatalogService.Domain.Errors;
using migApp.Shared.Domain.Specifications.Base;
using migApp.Shared.Results;

namespace CatalogService.Domain.Specifications.Common;

internal sealed class MarketsRequiredSpec<T> : Specification<T>
    where T : IMarketsContext
{
    public override Result IsSatisfiedBy(T ctx) =>
        ctx.Markets.Count == 0
            ? ProductErrors.MarketsRequired()
            : Result.Ok();
}