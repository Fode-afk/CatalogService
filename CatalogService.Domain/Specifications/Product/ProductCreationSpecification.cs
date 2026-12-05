using CatalogService.Domain.Contexts;
using CatalogService.Domain.Specifications.Common;
using migApp.Shared.Domain.Specifications.Base;

namespace CatalogService.Domain.Specifications.Product;

internal static class ProductCreationSpecification
{
    public static readonly ISpecification<ProductCreationContext> Spec =
        new VendorIsActiveSpec<ProductCreationContext>()
            .And(new CategoryIsActiveSpec<ProductCreationContext>())
            .And(new BrandIsAssignableSpec<ProductCreationContext>());
}