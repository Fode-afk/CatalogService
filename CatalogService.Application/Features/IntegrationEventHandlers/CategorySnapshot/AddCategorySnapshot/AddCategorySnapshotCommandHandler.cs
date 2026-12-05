using CatalogService.Application.Interfaces.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CatalogService.Application.Features.IntegrationEventHandlers.CategorySnapshot.AddCategorySnapshot;

public sealed class AddCategorySnapshotCommandHandler(
    IAppDbContext context,
    TimeProvider timeProvider) : IRequestHandler<AddCategorySnapshotCommand>
{
    public async Task Handle(AddCategorySnapshotCommand request, CancellationToken cancellationToken)
    {
        var exists = await context.CategorySnapshots
            .AnyAsync(x => x.CategoryId == request.CategoryId, cancellationToken);
        if (exists)
            return;

        var category = new Domain.Snapshots.CategorySnapshot(
            request.CategoryId,
            request.IsActive,
            timeProvider.GetUtcNow(),
            request.Version);

        context.CategorySnapshots.Add(category);

        await context.SaveChangesAsync(cancellationToken);
    }
}