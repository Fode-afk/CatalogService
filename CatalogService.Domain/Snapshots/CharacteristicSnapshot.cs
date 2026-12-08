using migApp.Shared.Enums.Characteristics;

namespace CatalogService.Domain.Snapshots;

public sealed class CharacteristicSnapshot(
    Guid characteristicId,
    string name,
    AttributeCharType charType,
    string? groupName,
    bool isUnifying,
    Guid categoryId,
    long version)
{
    public Guid CharacteristicId { get; } = characteristicId;
    public string Name { get; } = name;
    public AttributeCharType CharType { get; } = charType;
    public string? GroupName { get; } = groupName;
    public bool IsUnifying { get; } = isUnifying;
    public Guid CategoryId { get; } = categoryId;
    public long Version { get; } = version;
    public DateTimeOffset? DeletedAt { get; private set; }
    public bool IsDeleted => DeletedAt is not null;

    public bool TryMarkDeleted(DateTimeOffset at, long version)
    {
        if (version <= Version)
            return false;

        DeletedAt = at;

        return true;
    }

    public static CharacteristicSnapshot CreateTombstone(Guid characteristicId, DateTimeOffset at, long version) =>
        new(
            characteristicId, 
            name: string.Empty, 
            charType: AttributeCharType.Text,
            groupName: null, 
            isUnifying: false, 
            categoryId: Guid.Empty, 
            version) 
        { DeletedAt = at };
}