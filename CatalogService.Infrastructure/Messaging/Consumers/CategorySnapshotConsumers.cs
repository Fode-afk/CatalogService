using CatalogService.Application.Features.IntegrationEventHandlers.CategorySnapshot;
using MassTransit;
using MediatR;
using migApp.Shared.Messaging.IntegrationEvents.Categories;

namespace CatalogService.Infrastructure.Messaging.Consumers;

public sealed class CategorySnapshotConsumers(ISender sender) :
    IConsumer<CategoryCreatedIntegrationEvent>,
    IConsumer<CategoryActivatedIntegrationEvent>,
    IConsumer<CategoryDeactivatedIntegrationEvent>,
    IConsumer<CategoryDeletedIntegrationEvent>
{
    public Task Consume(ConsumeContext<CategoryCreatedIntegrationEvent> context) =>
        Upsert(context.Message.CategoryId, context.Message.IsActive, context.Message.Version, context.CancellationToken);

    public Task Consume(ConsumeContext<CategoryActivatedIntegrationEvent> context) =>
        Upsert(context.Message.CategoryId, context.Message.IsActive, context.Message.Version, context.CancellationToken);

    public Task Consume(ConsumeContext<CategoryDeactivatedIntegrationEvent> context) =>
        Upsert(context.Message.CategoryId, context.Message.IsActive, context.Message.Version, context.CancellationToken);

    public Task Consume(ConsumeContext<CategoryDeletedIntegrationEvent> context) =>
        sender.Send(new DeleteCategorySnapshotCommand(context.Message.CategoryId, context.Message.Version), context.CancellationToken);

    private Task Upsert(Guid id, bool isActive, long version, CancellationToken cancellationToken) =>
        sender.Send(new UpsertCategorySnapshotCommand(id, isActive, version), cancellationToken);
}