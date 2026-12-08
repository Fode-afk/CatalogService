using CatalogService.Application.Dtos;
using migApp.Shared.Application.Messaging;

namespace CatalogService.Application.Features.Commands.WithdrawProductPublishSubmission;

public sealed record WithdrawProductPublishSubmissionCommand(
    Guid ProductId, 
    Guid VendorId) : ICommand<ProductWriteAck>;