using migApp.Shared.Enums.Characteristics;

namespace CatalogService.Domain.Snapshots;

public sealed record CharacteristicSnapshot(
    Guid CharacteristicId,
    string Name,
    AttributeCharType CharType,
    string? GroupName,
    bool IsUnifying,
    Guid CategoryId);