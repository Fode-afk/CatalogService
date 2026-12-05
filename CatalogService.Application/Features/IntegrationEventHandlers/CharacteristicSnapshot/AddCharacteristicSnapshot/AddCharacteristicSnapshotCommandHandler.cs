using CatalogService.Application.Interfaces.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CatalogService.Application.Features.IntegrationEventHandlers.CharacteristicSnapshot.AddCharacteristicSnapshot;

public sealed class AddCharacteristicSnapshotCommandHandler(IAppDbContext context) : IRequestHandler<AddCharacteristicSnapshotCommand>
{
    public async Task Handle(AddCharacteristicSnapshotCommand request, CancellationToken cancellationToken)
    {
        var exists = await context.CharacteristicSnapshots
            .AnyAsync(x => x.CharacteristicId == request.CharacteristicId, cancellationToken);
        if (exists)
            return;

        var characteristic = new Domain.Snapshots.CharacteristicSnapshot(
            request.CharacteristicId,
            request.Name,
            request.CharType,
            request.GroupName,
            request.IsUnifying,
            request.CategoryId);

        context.CharacteristicSnapshots.Add(characteristic);

        await context.SaveChangesAsync(cancellationToken);
    }
}