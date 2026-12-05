using CatalogService.Domain.Models;
using CatalogService.Domain.ValueObjects;
using CatalogService.Infrastructure.Data.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using migApp.Shared.Domain.ValueObjects;

namespace CatalogService.Infrastructure.Data.Configurations;

internal sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products", Schemas.CatalogWrite);

        builder.HasKey(p => p.Id);

        builder.HasIndex(p => p.BrandId);
        builder.HasIndex(p => p.VendorId);
        builder.HasIndex(p => p.CategoryId);
        builder.HasIndex(p => p.ProductStatus);
        builder.HasIndex(p => p.Slug).IsUnique().HasFilter("[DeletedAt] IS NULL");
        builder.HasIndex(p => p.CreatedAt);
        builder.HasIndex(p => p.UpdatedAt);

        builder.Property(p => p.Name)
            .HasMaxLength(ProductName.MaxLength)
            .HasConversion(
                name => name.Value,
                value => ProductName.Create(value).Value);

        builder.Property(p => p.Slug)
            .HasMaxLength(Slug.MaxLength)
            .HasConversion(
                slug => slug.Value,
                value => Slug.Create(value).Value);

        builder.Property(p => p.Description)
            .HasMaxLength(Description.MaxLength)
            .HasConversion(
                description => description.Value,
                value => Description.Create(value).Value);

        builder.Property(p => p.ShortDescription)
            .HasMaxLength(ShortDescription.MaxLength)
            .HasConversion(
                shortDescription => shortDescription.Value,
                value => ShortDescription.Create(value).Value);

        builder.Property(p => p.ProductStatus)
            .HasConversion<string>()
            .HasMaxLength(100);

        builder.PrimitiveCollection(x => x.SuspensionReasons)
            .HasField("_suspensionReasons")
            .ElementType()
            .HasConversion<string>()
            .HasMaxLength(100);

        builder.Property(p => p.RejectionReason)
           .HasMaxLength(RejectionReason.MaxLength)
           .HasConversion(
               value => value != null ? value.Value : null,
               value => value != null ? RejectionReason.Create(value).Value : null);

        builder.Property(p => p.BlockReason)
            .HasMaxLength(BlockReason.MaxLength)
            .HasConversion(
                value => value != null ? value.Value : null,
                value => value != null ? BlockReason.Create(value).Value : null);

        builder.OwnsOne(p => p.SeoMetadata, seoBuilder =>
        {  
            seoBuilder.Property(m => m.Title)
                .HasMaxLength(SeoTitle.MaxLength)
                .HasColumnName("SeoTitle")
                .HasConversion(
                    title => title.Value,
                    value => SeoTitle.Create(value).Value);

            seoBuilder.Property(m => m.Description)
                .HasMaxLength(SeoDescription.MaxLength)
                .HasColumnName("SeoDescription")
                .HasConversion(
                    description => description.Value,
                    value => SeoDescription.Create(value).Value);

            seoBuilder.Property(m => m.Keywords)
                .HasMaxLength(SeoKeywords.MaxLength)
                .HasColumnName("SeoKeywords")
                .HasConversion(
                    keywords => keywords.Value,
                    value => SeoKeywords.Create(value).Value);
        });

        builder.Navigation(p => p.SeoMetadata).IsRequired();

        builder.OwnsMany(p => p.Attributes, a =>
        {
            a.WithOwner().HasForeignKey("ProductId");
            a.ToTable("ProductAttributes", Schemas.CatalogWrite);

            a.Property<int>("Id").ValueGeneratedOnAdd();
            a.HasKey("Id");

            a.Property(x => x.CharType)
                .HasConversion<string>()
                .HasMaxLength(50);

            a.Property(x => x.Name)
                .HasMaxLength(AttributeName.MaxLength)
                .HasConversion(
                    name => name.Value,
                    value => AttributeName.Create(value).Value);

            a.Property(x => x.Value)
                .HasMaxLength(AttributeValue.MaxLength)
                .HasConversion(
                    value => value != null ? value.Value : null,
                    value => value != null ? AttributeValue.Create(value).Value : null);

            a.Property(x => x.GroupName)
                .HasMaxLength(AttributeGroupName.MaxLength)
                .HasConversion(
                    g => g != null ? g.Value : null,
                    value => value != null ? AttributeGroupName.Create(value).Value : null);

            a.Property(x => x.IsUnifying).IsRequired();

            a.OwnsMany(x => x.VariableValues, v =>
            {
                v.WithOwner().HasForeignKey("AttributeId");
                v.ToTable("ProductAttributeVariableValues", Schemas.CatalogWrite);

                v.Property<int>("AttributeId");
                v.Property(x => x.ValueId);
                v.Property(x => x.Value)
                    .HasMaxLength(500);

                v.HasKey("AttributeId", nameof(AttributeVariableValue.ValueId));
            });

            a.Navigation(x => x.VariableValues)
                .UsePropertyAccessMode(PropertyAccessMode.Field);
        });


        builder.Navigation(p => p.Attributes)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.PrimitiveCollection(p => p.Tags)
            .HasField("_tags")
            .ElementType()
            .HasConversion(new TagConverter())
            .HasMaxLength(Tag.MaxLength);

        builder.PrimitiveCollection(p => p.Markets)
            .HasField("_markets")
            .ElementType()
            .HasConversion(new MarketConverter())
            .HasMaxLength(Market.CodeLength);

        builder.Property(x => x.Version)
            .IsConcurrencyToken();

        builder.HasQueryFilter(p => p.DeletedAt == null);
    }
}