using CatalogService.Application.Interfaces.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CatalogService.Application.Features.IntegrationEventHandlers.BrandSnapshot.AddBrandSnapshot;

public sealed class AddBrandSnapshotCommandHandler(
    IAppDbContext context,
    TimeProvider timeProvider) : IRequestHandler<AddBrandSnapshotCommand>
{
    public async Task Handle(AddBrandSnapshotCommand request, CancellationToken cancellationToken)
    {
        var exists = await context.BrandSnapshots
            .AnyAsync(x => x.BrandId == request.BrandId, cancellationToken);
        if (exists)
            return;

        var brand = new Domain.Snapshots.BrandSnapshot(
            request.BrandId,
            request.IsAssignable,
            timeProvider.GetUtcNow(),
            request.Version);

        context.BrandSnapshots.Add(brand);

        await context.SaveChangesAsync(cancellationToken);
    }
}
