using CatalogService.Domain.ValueObjects;
using migApp.Shared.Domain.Primitives;
using migApp.Shared.Enums.Products;

namespace CatalogService.Domain.DomainEvents;

public sealed record ProductSubmittedForPublishDomainEvent(
    Guid ProductId,
    Guid SubmissionId,
    Guid CategoryId,
    Guid VendorId,
    bool CanEditContent,
    bool CanEditOperationalData,
    ProductStatus ProductStatus,
    IReadOnlyList<SuspensionReason> SuspensionReasons,
    RejectionReason? RejectionReason,
    DateTimeOffset? SubmittedForPublishApprovalAt,
    bool IsVisiblePublicly,
    long Version) : IDomainEvent;
