using CatalogService.Domain.Contexts;
using CatalogService.Domain.Specifications.Common;
using migApp.Shared.Domain.Specifications.Base;

namespace CatalogService.Domain.Specifications.Product;

internal static class ProductRemoveVariantFromAttributesSpecification
{
    public static readonly ISpecification<ProductRemoveVariantFromAttributesContext> Spec =
       new VendorIsActiveSpec<ProductRemoveVariantFromAttributesContext>()
           .And(new CanEditContentSpec<ProductRemoveVariantFromAttributesContext>());
}
