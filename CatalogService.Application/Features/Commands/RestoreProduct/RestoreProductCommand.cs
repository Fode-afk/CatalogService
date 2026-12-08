using CatalogService.Application.Dtos;
using migApp.Shared.Application.Messaging;

namespace CatalogService.Application.Features.Commands.RestoreProduct;

public sealed record RestoreProductCommand(Guid ProductId, Guid VendorId) : ICommand<ProductWriteAck>;