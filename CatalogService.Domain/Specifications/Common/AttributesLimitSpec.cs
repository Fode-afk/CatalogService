using CatalogService.Domain.Abstractions;
using CatalogService.Domain.Errors;
using migApp.Shared.Domain.Specifications.Base;
using migApp.Shared.Results;

namespace CatalogService.Domain.Specifications.Common;

internal sealed class AttributesLimitSpec<T> : Specification<T>
    where T : IAttributesContext
{
    public override Result IsSatisfiedBy(T ctx) =>
        ctx.Attributes.Count > Models.Product.MaxAttributes
            ? ProductErrors.MaxAttributesReached(Models.Product.MaxAttributes) 
            : Result.Ok();
}