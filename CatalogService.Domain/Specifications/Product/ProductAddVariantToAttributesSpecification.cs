using CatalogService.Domain.Contexts;
using CatalogService.Domain.Specifications.Common;
using migApp.Shared.Domain.Specifications.Base;

namespace CatalogService.Domain.Specifications.Product;

internal static class ProductAddVariantToAttributesSpecification
{
    public static readonly ISpecification<ProductAddVariantToAttributesContext> Spec =
        new VendorIsActiveSpec<ProductAddVariantToAttributesContext>()
            .And(new CanEditContentSpec<ProductAddVariantToAttributesContext>());
}
