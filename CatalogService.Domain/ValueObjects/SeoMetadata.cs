namespace CatalogService.Domain.ValueObjects;

public sealed record SeoMetadata(
    SeoTitle Title, 
    SeoDescription Description,
    SeoKeywords Keywords);