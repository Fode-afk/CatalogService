using CatalogService.Domain.RequestData;
using CatalogService.Domain.ValueObjects;
using migApp.Shared.Results;
using migApp.Shared.Validation;

namespace CatalogService.Application.Features.Commands.UpdateProductInfo;

internal static class ProductUpdateInfoDataBuilder
{
    public static Result<ProductUpdateInfoData> Build(UpdateProductInfoCommand request)
    {
        var v = new ValidationCollector();

        var name = v.Validate(nameof(request.Name), ProductName.Create(request.Name));
        var slug = v.Validate(nameof(request.Slug), Slug.Create(request.Slug));
        var description = v.Validate(nameof(request.Description), Description.Create(request.Description));
        var shortDescription = v.Validate(nameof(request.ShortDescription), ShortDescription.Create(request.ShortDescription));
        var seoTitle = v.Validate(nameof(request.SeoTitle), SeoTitle.Create(request.SeoTitle));
        var seoDescription = v.Validate(nameof(request.SeoDescription), SeoDescription.Create(request.SeoDescription));
        var seoKeywords = v.Validate(nameof(request.SeoKeywords), SeoKeywords.Create(request.SeoKeywords));

        if (v.HasErrors)
            return v.ToError();

        return new ProductUpdateInfoData(
            name!,
            slug!,
            description!,
            shortDescription!,
            new SeoMetadata(seoTitle!, seoDescription!, seoKeywords!));
    }
}