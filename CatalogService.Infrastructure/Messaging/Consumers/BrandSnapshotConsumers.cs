using CatalogService.Application.Features.IntegrationEventHandlers.BrandSnapshot;
using MassTransit;
using MediatR;
using migApp.Shared.Messaging.IntegrationEvents.Brands;

namespace CatalogService.Infrastructure.Messaging.Consumers;

public sealed class BrandSnapshotConsumers(ISender sender) :
    IConsumer<BrandCreatedIntegrationEvent>,
    IConsumer<BrandActivatedIntegrationEvent>,
    IConsumer<BrandApprovedIntegrationEvent>,
    IConsumer<BrandDeactivatedIntegrationEvent>,
    IConsumer<BrandRejectedIntegrationEvent>,
    IConsumer<BrandDeletedIntegrationEvent>
{
    public Task Consume(ConsumeContext<BrandCreatedIntegrationEvent> context) =>
        Upsert(context.Message.BrandId, context.Message.IsAssignable, context.Message.Version, context.CancellationToken);

    public Task Consume(ConsumeContext<BrandActivatedIntegrationEvent> context) => 
        Upsert(context.Message.BrandId, context.Message.IsAssignable, context.Message.Version, context.CancellationToken);

    public Task Consume(ConsumeContext<BrandApprovedIntegrationEvent> context) =>
        Upsert(context.Message.BrandId, context.Message.IsAssignable, context.Message.Version, context.CancellationToken);

    public Task Consume(ConsumeContext<BrandDeactivatedIntegrationEvent> context) => 
        Upsert(context.Message.BrandId, context.Message.IsAssignable, context.Message.Version, context.CancellationToken);

    public Task Consume(ConsumeContext<BrandRejectedIntegrationEvent> context) =>
        Upsert(context.Message.BrandId, context.Message.IsAssignable, context.Message.Version, context.CancellationToken);

    public Task Consume(ConsumeContext<BrandDeletedIntegrationEvent> context) =>
        sender.Send(new DeleteBrandSnapshotCommand(context.Message.BrandId, context.Message.Version), context.CancellationToken);

    private Task Upsert(Guid id, bool isAssignable, long version, CancellationToken cancellationToken) =>
        sender.Send(new UpsertBrandSnapshotCommand(id, isAssignable, version), cancellationToken);
}