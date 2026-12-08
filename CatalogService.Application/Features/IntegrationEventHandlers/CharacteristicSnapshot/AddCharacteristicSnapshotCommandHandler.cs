using CatalogService.Application.Interfaces.Data;
using Microsoft.EntityFrameworkCore;
using migApp.Shared.Application.Messaging;
using migApp.Shared.Enums.Characteristics;

namespace CatalogService.Application.Features.IntegrationEventHandlers.CharacteristicSnapshot;

public sealed record AddCharacteristicSnapshotCommand(
    Guid CharacteristicId,
    string Name,
    AttributeCharType CharType,
    string? GroupName,
    bool IsUnifying,
    Guid CategoryId,
    long Version) : IIntegrationCommand;

public sealed class AddCharacteristicSnapshotCommandHandler(IAppDbContext context) : IIntegrationCommandHandler<AddCharacteristicSnapshotCommand>
{
    public async Task Handle(AddCharacteristicSnapshotCommand request, CancellationToken cancellationToken)
    {
        var exists = await context.CharacteristicSnapshots.AnyAsync(x => x.CharacteristicId == request.CharacteristicId, cancellationToken);
        if (exists)
            return;

        var characteristic = new Domain.Snapshots.CharacteristicSnapshot(
            request.CharacteristicId,
            request.Name,
            request.CharType,
            request.GroupName,
            request.IsUnifying,
            request.CategoryId,
            request.Version);

        context.CharacteristicSnapshots.Add(characteristic);

        await context.SaveChangesAsync(cancellationToken);
    }
}