using CatalogService.Domain.Contexts;
using CatalogService.Domain.Specifications.Common;
using migApp.Shared.Domain.Specifications.Base;

namespace CatalogService.Domain.Specifications.Product;

internal static class ProductRestoreSpecification
{
    public static readonly ISpecification<ProductRestoreContext> Spec =
        new VendorIsActiveSpec<ProductRestoreContext>();
}
