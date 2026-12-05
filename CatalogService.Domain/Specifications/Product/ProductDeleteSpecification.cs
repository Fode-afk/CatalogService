using CatalogService.Domain.Contexts;
using CatalogService.Domain.Specifications.Common;
using migApp.Shared.Domain.Specifications.Base;

namespace CatalogService.Domain.Specifications.Product;

internal static class ProductDeleteSpecification
{
    public static readonly ISpecification<ProductDeleteContext> Spec =
        new VendorIsActiveSpec<ProductDeleteContext>()
            .And(new CanEditContentSpec<ProductDeleteContext>());
}
