using CatalogService.Application.Interfaces.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using migApp.Shared.Application.Messaging;
using migApp.Shared.Domain.ValueObjects;

namespace CatalogService.Application.Features.IntegrationEventHandlers.ProductVariantPriceSnapshot;

public sealed record AddProductVariantPriceSnapshotCommand(
    Guid PriceId,
    Guid ProductVariantId,
    string Market,
    long Version) : IIntegrationCommand;

public sealed class AddProductVariantPriceSnapshotCommandHandler(
    IAppDbContext context,
    ILogger<AddProductVariantPriceSnapshotCommandHandler> logger) : IIntegrationCommandHandler<AddProductVariantPriceSnapshotCommand>
{
    public async Task Handle(AddProductVariantPriceSnapshotCommand request, CancellationToken cancellationToken)
    {
        var exists = await context.ProductVariantPriceSnapshots.AnyAsync(x => x.ProductVariantId == request.ProductVariantId, cancellationToken);
        if (exists)
            return;

        var marketResult = Market.Create(request.Market);
        if (marketResult.IsFailure)
        {
            logger.LogWarning(
                "Failed to create Market from code {MarketCode}. Error: {Error}",
                request.Market,
                marketResult.Error);
            return;
        }

        var productVariantPrice = new Domain.Snapshots.ProductVariantPriceSnapshot(
            request.PriceId,
            request.ProductVariantId,
            marketResult.Value,
            request.Version);

        context.ProductVariantPriceSnapshots.Add(productVariantPrice);

        await context.SaveChangesAsync(cancellationToken);
    }
}