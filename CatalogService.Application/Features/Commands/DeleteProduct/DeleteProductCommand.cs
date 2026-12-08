using migApp.Shared.Application.Messaging;

namespace CatalogService.Application.Features.Commands.DeleteProduct;

public sealed record DeleteProductCommand(Guid ProductId, Guid VendorId) : ICommand;