using CatalogService.Domain.Snapshots;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CatalogService.Infrastructure.Data.Configurations;

internal sealed class CharacteristicSnapshotConfiguration : IEntityTypeConfiguration<CharacteristicSnapshot>
{
    public void Configure(EntityTypeBuilder<CharacteristicSnapshot> builder)
    {
        builder.ToTable("CharacteristicSnapshots", Schemas.CatalogWrite);

        builder.HasKey(x => x.CharacteristicId);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(256);

        builder.Property(x => x.GroupName)
            .HasMaxLength(256);

        builder.Property(x => x.CharType)
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(x => x.IsUnifying).IsRequired();

        builder.HasIndex(x => x.CategoryId);

        builder.HasIndex(x => x.DeletedAt)
            .HasFilter("[DeletedAt] IS NOT NULL");

        builder.HasQueryFilter(x => x.DeletedAt == null);

        builder.Property(x => x.Version)
            .IsConcurrencyToken();
    }
}