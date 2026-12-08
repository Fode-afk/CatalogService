using CatalogService.Application.Features.IntegrationEventHandlers.ProductVariantSnapshot;
using MassTransit;
using MediatR;
using migApp.Shared.Messaging.IntegrationEvents.ProductVariants;

namespace CatalogService.Infrastructure.Messaging.Consumers;

public sealed class ProductVariantSnapshotConsumers(ISender sender) :
    IConsumer<ProductVariantCreatedIntegrationEvent>,
    IConsumer<ProductVariantImageAddedIntegrationEvent>,
    IConsumer<ProductVariantImageRemovedIntegrationEvent>,
    IConsumer<ProductVariantDeletedIntegrationEvent>
{
    public Task Consume(ConsumeContext<ProductVariantCreatedIntegrationEvent> context) =>
        sender.Send(new AddProductVariantSnapshotCommand(
            context.Message.ProductVariantId,
            context.Message.ProductId,
            context.Message.HasMainImage,
            context.Message.Version,
            context.Message.Attributes), context.CancellationToken);

    public Task Consume(ConsumeContext<ProductVariantImageAddedIntegrationEvent> context) =>
        sender.Send(new UpdateProductVariantSnapshotCommand(
            context.Message.ProductVariantId,
            context.Message.HasMainImage,
            context.Message.Version), context.CancellationToken);

    public Task Consume(ConsumeContext<ProductVariantImageRemovedIntegrationEvent> context) =>
        sender.Send(new UpdateProductVariantSnapshotCommand(
            context.Message.ProductVariantId,
            context.Message.HasMainImage,
            context.Message.Version), context.CancellationToken);

    public Task Consume(ConsumeContext<ProductVariantDeletedIntegrationEvent> context) =>
        sender.Send(new DeleteProductVariantSnapshotCommand(
            context.Message.ProductVariantId,
            context.Message.Version), context.CancellationToken);
}