using Diten.MdmService.Application.Features.Gs1CompanyPrefixes.Commands;
using Diten.MdmService.Application.Features.ProductItemSkuMaster.ProductIdentifiers;
using FluentValidation;

namespace Diten.MdmService.Application.Features.Gs1CompanyPrefixes.Validators;

/// <summary>The request's shape only (400); the prefix rule answers 422 GS1_PREFIX_INVALID in the handler (pack §12).</summary>
public sealed class AddGs1CompanyPrefixValidator : AbstractValidator<AddGs1CompanyPrefixCommand>
{
    public AddGs1CompanyPrefixValidator()
    {
        RuleFor(x => x.OperationId).NotEmpty().WithMessage(ProductIdentifierCodes.Invalid);
        RuleFor(x => x.Prefix).NotNull().WithMessage(ProductIdentifierCodes.Invalid);
    }
}
