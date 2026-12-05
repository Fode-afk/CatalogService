using CatalogService.Domain.Contexts;
using CatalogService.Domain.Specifications.Common;
using migApp.Shared.Domain.Specifications.Base;

namespace CatalogService.Domain.Specifications.Product;

internal static class ProductWithdrawPublishSubmissionSpecification
{
    public static readonly ISpecification<ProductWithdrawPublishSubmissionContext> Spec =
        new VendorIsActiveSpec<ProductWithdrawPublishSubmissionContext>();
}
