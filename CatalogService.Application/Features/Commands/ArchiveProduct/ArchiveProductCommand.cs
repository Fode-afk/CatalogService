using CatalogService.Application.Dtos;
using migApp.Shared.Application.Messaging;

namespace CatalogService.Application.Features.Commands.ArchiveProduct;

public sealed record ArchiveProductCommand(Guid ProductId, Guid VendorId) : ICommand<ProductWriteAck>;