using CatalogService.Domain.Contexts;
using CatalogService.Domain.Errors;
using CatalogService.Domain.Specifications.Common;
using migApp.Shared.Domain.Specifications.Base;

namespace CatalogService.Domain.Specifications.Product;

internal static class ProductUnpublishSpecification
{
    public static readonly ISpecification<ProductUnpublishContext> Spec =
        new VendorIsActiveSpec<ProductUnpublishContext>()
            .And(Specification<ProductUnpublishContext>.Create(
                ctx => ctx.CanEditOperationalData,
                ProductErrors.CannotEditOperationalData()));
}