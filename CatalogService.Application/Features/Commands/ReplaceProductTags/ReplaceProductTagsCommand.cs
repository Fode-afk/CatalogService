using CatalogService.Application.Dtos;
using migApp.Shared.Application.Messaging;

namespace CatalogService.Application.Features.Commands.ReplaceProductTags;

public sealed record ReplaceProductTagsCommand(
    Guid ProductId,
    Guid VendorId,
    List<string> Tags) : ICommand<ProductWriteAck>;