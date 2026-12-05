using CatalogService.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace CatalogService.Infrastructure.Data.Converters;

internal sealed class TagConverter() : ValueConverter<Tag, string>(
    t => t.Value,
    s => Tag.Create(s).Value);