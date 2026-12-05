using CatalogService.Domain.ValueObjects;
using migApp.Shared.Domain.Errors;
using migApp.Shared.Results;

namespace CatalogService.Application.Features.Commands.ReplaceProductTags;

internal static class ProductTagsReplacedDataBuilder
{
    public static Result<IReadOnlyCollection<Tag>> Build(ReplaceProductTagsCommand request)
    {
        var errors = new List<Error>();

        var tagResults = request.Tags
            .Select(Tag.Create)
            .ToList();

        errors.AddRange(tagResults
            .Where(r => r.IsFailure)
            .Select(r => r.Error));

        if (errors.Count > 0)
            return Error.Validation(
                CommonErrorCodes.ValidationFailed,
                new Dictionary<string, object>
                {
                    ["Errors"] = errors.Select(e => e.Code).ToList()
                });

        return tagResults.Select(a => a.Value).ToList();
    }
}
