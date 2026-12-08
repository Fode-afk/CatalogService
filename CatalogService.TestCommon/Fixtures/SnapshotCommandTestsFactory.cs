using CatalogService.Application.Features.IntegrationEventHandlers.BrandSnapshot;
using CatalogService.Application.Features.IntegrationEventHandlers.CategorySnapshot;
using CatalogService.Application.Features.IntegrationEventHandlers.CharacteristicSnapshot;
using CatalogService.Application.Features.IntegrationEventHandlers.ProductVariantPriceSnapshot;
using CatalogService.Application.Features.IntegrationEventHandlers.ProductVariantSnapshot;
using CatalogService.Application.Features.IntegrationEventHandlers.VendorSnapshot;
using migApp.Shared.Dtos.ProductVariant;
using migApp.Shared.Enums.Characteristics;

namespace CatalogService.TestCommon.Fixtures;

public static class SnapshotCommandTestsFactory
{
    public static AddBrandSnapshotCommand ValidAddBrandSnapshotCommand(
        Guid? brandId = null,
        bool isAssignable = true,
        long version = 0) =>
        new(
            brandId ?? Guid.NewGuid(),
            isAssignable,
            version);

    public static UpdateBrandSnapshotCommand ValidUpdateBrandSnapshotCommand(
        Guid? brandId = null,
        bool isAssignable = true,
        long version = 1) =>
        new(
            brandId ?? Guid.NewGuid(),
            isAssignable,
            version);

    public static DeleteBrandSnapshotCommand ValidDeleteBrandSnapshotCommand(Guid? brandId = null) =>
        new(brandId ?? Guid.NewGuid());

    public static AddCategorySnapshotCommand ValidAddCategorySnapshotCommand(
        Guid? categoryId = null,
        bool isActive = true,
        long version = 0) =>
        new(
            categoryId ?? Guid.NewGuid(),
            isActive,
            version);

    public static UpdateCategorySnapshotCommand ValidUpdateCategorySnapshotCommand(
        Guid? categoryId = null,
        bool isActive = true,
        long version = 1) =>
        new(
            categoryId ?? Guid.NewGuid(),
            isActive,
            version);

    public static DeleteCategorySnapshotCommand ValidDeleteCategorySnapshotCommand(Guid? categoryId = null) =>
        new(categoryId ?? Guid.NewGuid());

    public static AddCharacteristicSnapshotCommand ValidAddCharacteristicSnapshotCommand(
        Guid? characteristicId = null,
        string name = "Color",
        AttributeCharType charType = AttributeCharType.Text,
        string? groupName = null,
        bool isUnifying = false,
        Guid? categoryId = null,
        long version = 0) =>
        new(
            characteristicId ?? Guid.NewGuid(),
            name,
            charType,
            groupName,
            isUnifying,
            categoryId ?? Guid.NewGuid());

    public static DeleteCharacteristicSnapshotCommand ValidDeleteCharacteristicSnapshotCommand(Guid? characteristicId = null) =>
        new(characteristicId ?? Guid.NewGuid());

    public static AddProductVariantPriceSnapshotCommand ValidAddProductVariantPriceSnapshotCommand(
        Guid? productVariantId = null,
        Guid? productId = null,
        bool hasPrice = true,
        long version = 0) =>
        new(
            productVariantId ?? Guid.NewGuid(),
            productId ?? Guid.NewGuid(),
            "hasPrice");

    //public static UpdateProductVariantPriceSnapshotCommand ValidUpdateProductVariantPriceSnapshotCommand(
    //    Guid? productVariantId = null,
    //    bool hasPrice = true,
    //    long version = 1) =>
    //    new(
    //        productVariantId ?? Guid.NewGuid(),
    //        hasPrice,
    //        version);

    public static DeleteProductVariantPriceSnapshotCommand ValidDeleteProductVariantPriceSnapshotCommand(Guid? productVariantId = null) =>
        new(productVariantId ?? Guid.NewGuid());

    public static AddProductVariantSnapshotCommand ValidAddProductVariantSnapshotCommand(
        Guid? productVariantId = null,
        Guid? productId = null,
        bool hasMainImage = true,
        long version = 0,
        List<VariantAttributeDto>? characteristicValues = null) =>
        new(
            productVariantId ?? Guid.NewGuid(),
            productId ?? Guid.NewGuid(),
            hasMainImage,
            version,
            characteristicValues ?? []);

    public static VariantAttributeDto ValidVariantAttributeDto(
        Guid? characteristicId = null,
        string name = "Color",
        string value = "Red",
        AttributeCharType charType = AttributeCharType.Text,
        string? groupName = null) =>
        new(
            characteristicId ?? Guid.NewGuid(),
            name,
            value,
            charType,
            groupName);

    public static UpdateProductVariantSnapshotCommand ValidUpdateProductVariantSnapshotCommand(
        Guid? productVariantId = null,
        bool hasMainImage = true,
        long version = 1) =>
        new(
            productVariantId ?? Guid.NewGuid(),
            hasMainImage,
            version);

    public static DeleteProductVariantSnapshotCommand ValidDeleteProductVariantSnapshotCommand(Guid? productVariantId = null) =>
        new(productVariantId ?? Guid.NewGuid());

    public static AddVendorSnapshotCommand ValidAddVendorSnapshotCommand(
        Guid? vendorId = null,
        bool isActive = true,
        long version = 0) =>
        new(
            vendorId ?? Guid.NewGuid(),
            isActive,
            [],
            version);

    public static UpdateVendorSnapshotCommand ValidUpdateVendorSnapshotCommand(
        Guid? vendorId = null,
        bool isActive = true,
        long version = 1) =>
        new(
            vendorId ?? Guid.NewGuid(),
            isActive,
            version);

    public static DeleteVendorSnapshotCommand ValidDeleteVendorSnapshotCommand(Guid? vendorId = null) =>
        new(vendorId ?? Guid.NewGuid());
}
