using CatalogService.Application.Interfaces.Jobs;
using CatalogService.Application.Messaging;
using Hangfire;
using MassTransit;

namespace CatalogService.Infrastructure.Messaging.Consumers;

public sealed class BackgroundJobsConsumers(IBackgroundJobClient backgroundJobClient) :
    IConsumer<SuspendBrandProductsRequested>,
    IConsumer<SuspendCategoryProductsRequested>,
    IConsumer<SuspendVendorProductsRequested>,
    IConsumer<RestrictVendorProductsMarketsRequested>,
    IConsumer<DeleteVendorProductsRequested>
{
    public Task Consume(ConsumeContext<SuspendBrandProductsRequested> context)
    {
        backgroundJobClient.Enqueue<ISuspendBrandProductsJob>(
            job => job.Execute(context.Message.BrandId, CancellationToken.None));
        return Task.CompletedTask;
    }

    public Task Consume(ConsumeContext<SuspendCategoryProductsRequested> context)
    {
        backgroundJobClient.Enqueue<ISuspendCategoryProductsJob>(
            job => job.Execute(context.Message.CategoryId, CancellationToken.None));
        return Task.CompletedTask;
    }

    public Task Consume(ConsumeContext<SuspendVendorProductsRequested> context)
    {
        backgroundJobClient.Enqueue<ISuspendVendorProductsJob>(
            job => job.Execute(context.Message.VendorId, CancellationToken.None));
        return Task.CompletedTask;
    }

    public Task Consume(ConsumeContext<RestrictVendorProductsMarketsRequested> context)
    {
        backgroundJobClient.Enqueue<IRestrictVendorProductsMarketsJob>(
            job => job.Execute(context.Message.VendorId, CancellationToken.None));
        return Task.CompletedTask;
    }

    public Task Consume(ConsumeContext<DeleteVendorProductsRequested> context)
    {
        backgroundJobClient.Enqueue<IDeleteVendorProductsJob>(
            job => job.Execute(context.Message.VendorId, CancellationToken.None));
        return Task.CompletedTask;
    }
}