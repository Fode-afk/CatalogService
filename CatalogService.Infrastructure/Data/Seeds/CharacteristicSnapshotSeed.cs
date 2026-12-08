using CatalogService.Domain.Snapshots;
using migApp.Shared.Enums.Characteristics;

namespace CatalogService.Infrastructure.Data.Seeds;

internal static class CharacteristicSnapshotSeed
{
    public static readonly List<CharacteristicSnapshot> Data =
    [
        new(
            Guid.Parse("11111111-1111-1111-1111-111111111111"),
            "Диагональ экрана",
            AttributeCharType.Numeric,
            "Экран",
            false,
            Guid.Parse("60000000-0000-0000-0000-000000000001"),
            1),

        new(
            Guid.Parse("11111111-1111-1111-1111-111111111112"),
            "Разрешение экрана",
            AttributeCharType.Text,
            "Экран",
            false,
            Guid.Parse("60000000-0000-0000-0000-000000000001"),
            2),

        // Единственный объединяющий атрибут
        new(
            Guid.Parse("11111111-1111-1111-1111-111111111113"),
            "Модель",
            AttributeCharType.Text,
            "Общие",
            true,
            Guid.Parse("60000000-0000-0000-0000-000000000001"),
            3),

        new(
            Guid.Parse("11111111-1111-1111-1111-111111111114"),
            "Цвет",
            AttributeCharType.Text,
            "Общие",
            false,
            Guid.Parse("60000000-0000-0000-0000-000000000001"),
            4),

        new(
            Guid.Parse("11111111-1111-1111-1111-111111111115"),
            "Объем памяти",
            AttributeCharType.Numeric,
            "Память",
            false,
            Guid.Parse("60000000-0000-0000-0000-000000000001"),
            5),

        new(
            Guid.Parse("11111111-1111-1111-1111-111111111116"),
            "Поддержка 5G",
            AttributeCharType.Boolean,
            "Сеть",
            false,
            Guid.Parse("60000000-0000-0000-0000-000000000001"),
            6)
    ];
}