using CatalogService.Domain.Errors;
using CatalogService.Domain.Models;
using CatalogService.Domain.Snapshots;
using CatalogService.Domain.ValueObjects;
using migApp.Shared.Results;
using migApp.Shared.Validation;

namespace CatalogService.Application.Features.Commands.ReplaceProductAttributes;

internal static class ProductReplaceAttributesDataBuilder
{
    public static Result<List<ProductAttribute>> Build(
        ReplaceProductAttributesCommand request,
        List<CharacteristicSnapshot> characteristicSnapshots)
    {
        var v = new ValidationCollector();
        var attributes = new List<ProductAttribute>();

        var snapshotMap = characteristicSnapshots.ToDictionary(x => x.CharacteristicId);

        foreach (var (characteristicId, value) in request.Attributes)
        {
            var field = $"Attributes[{characteristicId}]";

            if (!snapshotMap.TryGetValue(characteristicId, out var snapshot))
            {
                v.Add(field, CharacteristicSnapshotErrors.NotFound());
                continue;
            }

            var errorsBefore = v.Count;

            AttributeGroupName? groupName = null;
            if (!string.IsNullOrWhiteSpace(snapshot.GroupName))
                groupName = v.Validate(field, AttributeGroupName.Create(snapshot.GroupName));

            var name = v.Validate(field, AttributeName.Create(snapshot.Name));
            var attributeValue = v.Validate(field, AttributeValue.Create(value));

            if (v.Count != errorsBefore)
                continue;

            attributes.Add(ProductAttribute.Create(
                snapshot.CharacteristicId,
                name!,
                attributeValue!,
                snapshot.CharType,
                groupName,
                snapshot.IsUnifying));
        }

        if (v.HasErrors)
            return v.ToError();

        return attributes;
    }
}