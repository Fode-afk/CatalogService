using CatalogService.Domain.RequestData;
using CatalogService.Domain.ValueObjects;
using migApp.Shared.Domain.Errors;
using migApp.Shared.Results;

namespace CatalogService.Application.Features.Commands.UpdateProductInfo;

internal static class ProductUpdateInfoDataBuilder
{
    public static Result<ProductUpdateInfoData> Build(UpdateProductInfoCommand request)
    {
        var errors = new List<Error>();

        var nameResult = ProductName.Create(request.Name);
        if (nameResult.IsFailure)
            errors.Add(nameResult.Error);

        var slugResult = Slug.Create(request.Slug);
        if (slugResult.IsFailure)
            errors.Add(slugResult.Error);

        var descriptionResult = Description.Create(request.Description);
        if (descriptionResult.IsFailure)
            errors.Add(descriptionResult.Error);

        var shortDescriptionResult = ShortDescription.Create(request.ShortDescription);
        if (shortDescriptionResult.IsFailure)
            errors.Add(shortDescriptionResult.Error);

        var seoTitleResult = SeoTitle.Create(request.SeoTitle);
        if (seoTitleResult.IsFailure)
            errors.Add(seoTitleResult.Error);

        var seoDescriptionResult = SeoDescription.Create(request.SeoDescription);
        if (seoDescriptionResult.IsFailure)
            errors.Add(seoDescriptionResult.Error);

        var seoKeywordsResult = SeoKeywords.Create(request.SeoKeywords);
        if (seoKeywordsResult.IsFailure)
            errors.Add(seoKeywordsResult.Error);

        var seoMetadata = new SeoMetadata(
                seoTitleResult.Value,
                seoDescriptionResult.Value,
                seoKeywordsResult.Value);

        if (errors.Count > 0)
            return Error.Validation(
                CommonErrorCodes.ValidationFailed,
                new Dictionary<string, object>
                {
                    ["Errors"] = errors.Select(e => e.Code).ToList()
                });

        return new ProductUpdateInfoData(
            nameResult.Value,
            slugResult.Value,
            descriptionResult.Value,
            shortDescriptionResult.Value,
            seoMetadata);
    }
}
