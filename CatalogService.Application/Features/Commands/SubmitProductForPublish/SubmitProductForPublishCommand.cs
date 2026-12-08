using CatalogService.Application.Dtos;
using migApp.Shared.Application.Messaging;

namespace CatalogService.Application.Features.Commands.SubmitProductForPublish;

public sealed record SubmitProductForPublishCommand(Guid ProductId, Guid VendorId) : ICommand<ProductWriteAck>;