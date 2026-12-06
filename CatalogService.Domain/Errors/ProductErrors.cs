using migApp.Shared.Results;

namespace CatalogService.Domain.Errors;

public static class ProductErrors
{
    public static Error NoVariations() =>
        Error.InvalidArgument(ProductErrorCodes.NoVariations,
            "No variations available.");

    public static Error AttributesRequired() =>
        Error.InvalidArgument(ProductErrorCodes.AttributesRequired,
            "Attributes are required.");

    public static Error TagsRequired() =>
        Error.InvalidArgument(ProductErrorCodes.TagsRequired,
            "Tags are required.");

    public static Error MarketsRequired() =>
        Error.InvalidArgument(ProductErrorCodes.MarketsRequired,
            "Markets are required.");

    public static Error DuplicateMarket() =>
        Error.InvalidArgument(ProductErrorCodes.DuplicateMarket,
            "Duplicate market.");

    public static Error MarketNotAllowedForVendor() =>
        Error.FailedPrecondition(ProductErrorCodes.MarketNotAllowedForVendor,
            "Market not allowed for vendor.");

    public static Error MaxAttributesReached(int maxAttributes) =>
        Error.FailedPrecondition(ProductErrorCodes.MaxAttributesReached,
            $"Maximum number of attributes ({maxAttributes}) reached.",
            ErrorMetadata.Max(maxAttributes));

    public static Error MaxTagsReached(int maxTags) =>
        Error.FailedPrecondition(ProductErrorCodes.MaxTagsReached,
            $"Maximum number of tags ({maxTags}) reached.",
            ErrorMetadata.Max(maxTags));

    public static Error NotFound() =>
        Error.NotFound(ProductErrorCodes.NotFound,
            "Product not found.");

    public static Error CannotEditContent() =>
        Error.FailedPrecondition(ProductErrorCodes.CannotEditContent,
            "The product cannot be edited.");

    public static Error VendorMismatch() =>
        Error.PermissionDenied(ProductErrorCodes.VendorMismatch,
            "Vendor mismatch.");

    public static Error AlreadyExists() =>  
        Error.AlreadyExists(ProductErrorCodes.AlreadyExists,
            "Product with the same slug already exists.");

    public static Error StaleSubmission() =>
        Error.Aborted(ProductErrorCodes.StaleSubmission,
            "Stale submission.");

    public static Error CannotBlockUnpublished() =>
        Error.FailedPrecondition(ProductErrorCodes.CannotBlockUnpublished,
            "Cannot block unpublished product.");

    public static Error CannotUnblockNotBlocked() =>
        Error.FailedPrecondition(ProductErrorCodes.CannotUnblockNotBlocked,
            "Cannot unblock product which is not blocked.");

    public static Error CannotEditOperationalData() =>
        Error.FailedPrecondition(ProductErrorCodes.CannotEditOperationalData,
            "Cannot edit operational data.");

    public static Error Inactive() =>
        Error.FailedPrecondition(ProductErrorCodes.Inactive,
            "Product inactive.");

    public static Error PricesMissingForMarkets() =>
        Error.FailedPrecondition(ProductErrorCodes.PricesMissingForMarkets,
            "Prices are missing for markets.");
}

public static class ProductErrorCodes
{
    public const string NoVariations = "Product.NoVariations";
    public const string AttributesRequired = "Product.AttributesRequired";
    public const string TagsRequired = "Product.TagsRequired";
    public const string MarketsRequired = "Product.MarketsRequired";
    public const string DuplicateMarket = "Product.DuplicateMarket";
    public const string MarketNotAllowedForVendor = "Product.MarketNotAllowedForVendor";
    public const string MaxAttributesReached = "Product.MaxAttributesReached";
    public const string MaxTagsReached = "Product.MaxTagsReached";
    public const string NotFound = "Product.NotFound";
    public const string InvalidId = "Product.InvalidId";
    public const string CannotEditContent = "Product.CannotEditContent";
    public const string VendorMismatch = "Product.VendorMismatch";
    public const string AlreadyExists = "Product.AlreadyExists";
    public const string StaleSubmission = "Product.StaleSubmission";
    public const string CannotBlockUnpublished = "Product.CannotBlockUnpublished";
    public const string CannotUnblockNotBlocked = "Product.CannotUnblockNotBlocked";
    public const string CannotEditOperationalData = "Product.CannotEditOperationalData";
    public const string Inactive = "Product.Inactive";
    public const string PricesMissingForMarkets = "Product.PricesMissingForMarkets";
}