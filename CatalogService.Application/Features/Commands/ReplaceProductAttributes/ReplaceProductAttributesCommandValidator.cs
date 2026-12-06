using CatalogService.Domain.Errors;
using CatalogService.Domain.Models;
using FluentValidation;

namespace CatalogService.Application.Features.Commands.ReplaceProductAttributes;

public sealed class ReplaceProductAttributesCommandValidator : AbstractValidator<ReplaceProductAttributesCommand>
{
    public ReplaceProductAttributesCommandValidator()
    {
        RuleFor(x => x.ProductId)
            .NotEmpty().WithErrorCode(ProductErrorCodes.InvalidId);

        RuleFor(x => x.VendorId)
            .NotEmpty().WithErrorCode(ProductErrorCodes.InvalidId);

        RuleFor(x => x.Attributes)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .Must(x => x.Count > 0).WithErrorCode(ProductErrorCodes.AttributesRequired)
            .Must(x => x.Count <= Product.MaxAttributes).WithErrorCode(ProductErrorCodes.MaxAttributesReached);
    }
}