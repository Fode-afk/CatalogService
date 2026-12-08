using CatalogService.Domain.DomainEvents;
using MassTransit;
using migApp.Shared.Domain.Primitives;
using migApp.Shared.Messaging.IntegrationEvents.Products;

namespace CatalogService.Infrastructure.Messaging.IntegrationEvents.Handlers;

public sealed class ProductDeletedDomainEventHandler(IPublishEndpoint publish) : IPreCommitDomainEventHandler<ProductDeletedDomainEvent>
{
    public async Task Handle(ProductDeletedDomainEvent notification, CancellationToken cancellationToken) => 
        await publish.Publish(new ProductDeletedIntegrationEvent(notification.ProductId, notification.Version), cancellationToken);
}