using CatalogService.Application.Interfaces.Data;
using CatalogService.Application.Interfaces.Metrics;
using CatalogService.Application.Logging;
using CatalogService.Domain.Errors;
using CatalogService.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using migApp.Shared.Application.Messaging;

namespace CatalogService.Application.Features.IntegrationEventHandlers.Product;

public sealed record ApproveProductPublishCommand(Guid ProductId, Guid SubmissionId) : IIntegrationCommand;

public sealed class ApproveProductPublishCommandHandler(
    IAppDbContext context,
    ICatalogMetrics metrics,
    ILogger<ApproveProductPublishCommandHandler> logger,    
    TimeProvider timeProvider) : IIntegrationCommandHandler<ApproveProductPublishCommand>
{
    public async Task Handle(ApproveProductPublishCommand request, CancellationToken cancellationToken)
    {
        var product = await context.Products
            .FirstOrDefaultAsync(p => p.Id == request.ProductId, cancellationToken);

        if (product == null)
        {
            metrics.RecordProductNotFound();
            throw new ProductNotFoundException(request.ProductId);
        }

        var result = product.ApprovePublish(request.SubmissionId, timeProvider.GetUtcNow());

        if (result.IsFailure && result.Error.Code == ProductErrorCodes.StaleSubmission)
        {
            logger.IgnoredStaleDecision(request.SubmissionId, request.ProductId);
            return; 
        }

        if (result.IsFailure)
        {
            logger.FailedToApproveProductPublish(request.SubmissionId, request.ProductId, result.Error.Message);
            return;
        }

        await context.SaveChangesAsync(cancellationToken);
    }
}
