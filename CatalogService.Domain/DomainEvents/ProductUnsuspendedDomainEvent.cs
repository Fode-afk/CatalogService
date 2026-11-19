using migApp.Shared.Domain.Primitives;
using migApp.Shared.Enums.Products;

namespace CatalogService.Domain.DomainEvents;

public sealed record ProductUnsuspendedDomainEvent(
    Guid ProductId,
    Guid CategoryId,
    Guid VendorId,
    bool CanEditContent,
    bool CanEditOperationalData,
    ProductStatus ProductStatus,
    IReadOnlyList<SuspensionReason> SuspensionReasons,
    bool IsVisiblePublicly,
    long Version) : IDomainEvent;