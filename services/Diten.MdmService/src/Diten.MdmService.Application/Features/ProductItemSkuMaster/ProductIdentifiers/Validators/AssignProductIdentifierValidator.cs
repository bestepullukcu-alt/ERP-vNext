using Diten.MdmService.Application.Features.ProductItemSkuMaster.ProductIdentifiers.Commands;
using FluentValidation;

namespace Diten.MdmService.Application.Features.ProductItemSkuMaster.ProductIdentifiers.Validators;

/// <summary>The request's shape only (400); the GS1 and status rules answer their own codes in the handler (pack §12).</summary>
public sealed class AssignProductIdentifierValidator : AbstractValidator<AssignProductIdentifierCommand>
{
    public AssignProductIdentifierValidator()
    {
        RuleFor(x => x.OperationId).NotEmpty().WithMessage(ProductIdentifierCodes.Invalid);
        RuleFor(x => x.TargetId).NotEmpty().WithMessage(ProductIdentifierCodes.Invalid);
        RuleFor(x => x.Gtin).NotEmpty().WithMessage(ProductIdentifierCodes.Invalid);
        RuleFor(x => x.PackagingLevel).NotEmpty().WithMessage(ProductIdentifierCodes.Invalid);
        RuleFor(x => x.TargetKind).NotEmpty().WithMessage(ProductIdentifierCodes.Invalid);
        RuleFor(x => x.Origin).NotEmpty().WithMessage(ProductIdentifierCodes.Invalid);
    }
}
