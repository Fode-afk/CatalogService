using CatalogService.Application.Dtos;
using migApp.Shared.Application.Messaging;

namespace CatalogService.Application.Features.Commands.UnpublishProduct;

public sealed record UnpublishProductCommand(Guid ProductId, Guid VendorId) : ICommand<ProductWriteAck>;