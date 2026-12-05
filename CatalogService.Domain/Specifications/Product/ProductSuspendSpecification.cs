using CatalogService.Domain.Contexts;
using CatalogService.Domain.Errors;
using migApp.Shared.Domain.Specifications.Base;

namespace CatalogService.Domain.Specifications.Product;

internal static class ProductSuspendSpecification
{
    public static readonly ISpecification<ProductSuspendContext> Spec =
        Specification<ProductSuspendContext>.Create(
            ctx => ctx.CanEditOperationalData,
            ProductErrors.CannotEditOperationalData());
}
