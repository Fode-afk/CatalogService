using CatalogService.Application.Interfaces.Data;
using CatalogService.Application.Interfaces.Metrics;
using Microsoft.EntityFrameworkCore;
using migApp.Shared.Application.Messaging;

namespace CatalogService.Application.Features.IntegrationEventHandlers.CharacteristicSnapshot;

public sealed record DeleteCharacteristicSnapshotCommand(Guid CharacteristicId, long Version) : IIntegrationCommand;

public sealed class DeleteCharacteristicSnapshotCommandHandler(
    IAppDbContext context,
    ICatalogMetrics metrics,
    TimeProvider timeProvider) : IIntegrationCommandHandler<DeleteCharacteristicSnapshotCommand>
{
    public async Task Handle(DeleteCharacteristicSnapshotCommand request, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();

        var snapshot = await context.CharacteristicSnapshots
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(c => c.CharacteristicId == request.CharacteristicId, cancellationToken);

        if (snapshot is null)
        {
            context.CharacteristicSnapshots.Add(
                Domain.Snapshots.CharacteristicSnapshot.CreateTombstone(request.CharacteristicId, now, request.Version));

            await context.SaveChangesAsync(cancellationToken);
            return;
        }

        if (!snapshot.TryMarkDeleted(now,request.Version))
        {
            metrics.RecordSnapshotOutdated(nameof(DeleteCharacteristicSnapshotCommand));
            return;
        }

        await context.SaveChangesAsync(cancellationToken);
    }
}
