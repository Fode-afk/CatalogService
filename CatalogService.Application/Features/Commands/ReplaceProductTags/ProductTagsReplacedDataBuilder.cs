using CatalogService.Domain.ValueObjects;
using migApp.Shared.Results;
using migApp.Shared.Validation;

namespace CatalogService.Application.Features.Commands.ReplaceProductTags;

internal static class ProductTagsReplacedDataBuilder
{
    public static Result<IReadOnlyCollection<Tag>> Build(ReplaceProductTagsCommand request)
    {
        var v = new ValidationCollector();
        var tags = new List<Tag>(request.Tags.Count);

        for (var i = 0; i < request.Tags.Count; i++)
        {
            var tag = v.Validate($"Tags[{i}]", Tag.Create(request.Tags[i]));
            if (tag is not null)
                tags.Add(tag);
        }

        if (v.HasErrors)
            return v.ToError();

        return tags;
    }
}