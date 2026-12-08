using CatalogService.Application.Features.IntegrationEventHandlers.ProductVariantPriceSnapshot;
using MassTransit;
using MediatR;
using migApp.Shared.Messaging.IntegrationEvents.Pricing;

namespace CatalogService.Infrastructure.Messaging.Consumers;

public sealed class PriceSnapshotConsumers(ISender sender) :
    IConsumer<PriceCreatedIntegrationEvent>,
    IConsumer<PriceArchivedIntegrationEvent>
{
    public Task Consume(ConsumeContext<PriceCreatedIntegrationEvent> context) =>
        sender.Send(new AddProductVariantPriceSnapshotCommand(
            context.Message.PriceId,
            context.Message.ProductVariantId,
            context.Message.Market,
            context.Message.Version), context.CancellationToken);

    public Task Consume(ConsumeContext<PriceArchivedIntegrationEvent> context) =>
        sender.Send(new DeleteProductVariantPriceSnapshotCommand(context.Message.PriceId, context.Message.Version), context.CancellationToken);
}