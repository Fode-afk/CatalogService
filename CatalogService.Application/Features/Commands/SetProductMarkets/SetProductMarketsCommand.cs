using CatalogService.Application.Dtos;
using migApp.Shared.Application.Messaging;

namespace CatalogService.Application.Features.Commands.SetProductMarkets;

public sealed record SetProductMarketsCommand(
    Guid ProductId,
    Guid VendorId,
    List<string> Markets) : ICommand<ProductWriteAck>;