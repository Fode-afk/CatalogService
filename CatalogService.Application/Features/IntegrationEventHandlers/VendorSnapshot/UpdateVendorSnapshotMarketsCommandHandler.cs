using CatalogService.Application.Interfaces.Data;
using CatalogService.Application.Interfaces.Metrics;
using CatalogService.Application.Messaging;
using CatalogService.Domain.Exceptions;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using migApp.Shared.Application.Messaging;
using migApp.Shared.Domain.ValueObjects;

namespace CatalogService.Application.Features.IntegrationEventHandlers.VendorSnapshot;

public sealed record UpdateVendorSnapshotMarketsCommand(
    Guid VendorId,
    List<string> Markets,
    long Version) : IIntegrationCommand;

public sealed class UpdateVendorSnapshotMarketsCommandHandler(
    IAppDbContext context,
    IPublishEndpoint publish,
    ICatalogMetrics metrics,
    ILogger<UpdateVendorSnapshotMarketsCommandHandler> logger,
    TimeProvider timeProvider) : IIntegrationCommandHandler<UpdateVendorSnapshotMarketsCommand>
{
    public async Task Handle(UpdateVendorSnapshotMarketsCommand request, CancellationToken cancellationToken)
    {
        var snapshot = await context.VendorSnapshots
            .FirstOrDefaultAsync(v => v.VendorId == request.VendorId, cancellationToken);

        if (snapshot == null)
        {
            metrics.RecordSnapshotNotFound("Vendor");
            throw new SnapshotNotFoundException("Vendor", request.VendorId);
        }

        List<Market> markets = [];

        foreach (var marketCode in request.Markets)
        {
            var marketResult = Market.Create(marketCode);

            if (marketResult.IsFailure)
            {
                logger.LogWarning(
                   "Failed to create Market from code {MarketCode}. Error: {Error}",
                   marketCode,
                   marketResult.Error);
                return;
            }

            markets.Add(marketResult.Value);
        }

        var previous = snapshot.Markets.ToHashSet();
        var current = markets.ToHashSet();
        var removed = previous.Except(current).ToList();

        var applied = snapshot.TryApply(
            markets,
            timeProvider.GetUtcNow(),
            request.Version);

        if (!applied)
        {
            metrics.RecordSnapshotOutdated(nameof(UpdateVendorSnapshotMarketsCommand));
            return;
        }

        if (removed.Count > 0)
            await publish.Publish(new RestrictVendorProductsMarketsRequested(request.VendorId), cancellationToken);

        await context.SaveChangesAsync(cancellationToken);
    }
}
