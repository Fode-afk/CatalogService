using CatalogService.Application.Interfaces.Data;
using CatalogService.Application.Interfaces.Jobs;
using CatalogService.Application.Interfaces.Metrics;
using CatalogService.Domain.Exceptions;
using Hangfire;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CatalogService.Application.Features.IntegrationEventHandlers.BrandSnapshot.UpdateBrandSnapshot;

public sealed class UpdateBrandSnapshotCommandHandler(
    IAppDbContext context,
    IBackgroundJobClient backgroundJobClient,
    ICatalogMetrics metrics,
    TimeProvider timeProvider) : IRequestHandler<UpdateBrandSnapshotCommand>
{
    public async Task Handle(UpdateBrandSnapshotCommand request, CancellationToken cancellationToken)
    {
        var snapshot = await context.BrandSnapshots
           .FirstOrDefaultAsync(b => b.BrandId == request.BrandId, cancellationToken);

        if (snapshot == null)
        {
            metrics.RecordSnapshotNotFound("Brand");
            throw new SnapshotNotFoundException("Brand", request.BrandId);
        }

        var isAssignableChanged = snapshot.IsAssignable != request.IsAssignable;

        await using var transaction = await context.BeginTransactionAsync(cancellationToken);

        var applied = snapshot.TryApply(
            request.IsAssignable,
            timeProvider.GetUtcNow(),
            request.Version);

        if (!applied)
        {
            metrics.RecordSnapshotOutdated(nameof(UpdateBrandSnapshotCommand));
            return;
        }

        await context.SaveChangesAsync(cancellationToken);

        if (isAssignableChanged)
            backgroundJobClient.Enqueue<ISuspendBrandProductsJob>(
                job => job.Execute(request.BrandId, CancellationToken.None));

        await transaction.CommitAsync(cancellationToken);
    }
}
