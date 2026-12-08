using CatalogService.Application.Dtos;
using migApp.Shared.Application.Messaging;

namespace CatalogService.Application.Features.Commands.ReplaceProductAttributes;

public sealed record ReplaceProductAttributesCommand(
    Guid ProductId,
    Guid VendorId,
    Dictionary<Guid, string> Attributes) : ICommand<ProductWriteAck>;