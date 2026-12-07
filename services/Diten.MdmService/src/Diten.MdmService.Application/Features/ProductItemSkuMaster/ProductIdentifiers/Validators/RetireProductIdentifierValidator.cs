using Diten.MdmService.Application.Features.ProductItemSkuMaster.ProductIdentifiers.Commands;
using FluentValidation;

namespace Diten.MdmService.Application.Features.ProductItemSkuMaster.ProductIdentifiers.Validators;

/// <summary>Pack §12: a retirement needs a reason of 1–500 characters (400).</summary>
public sealed class RetireProductIdentifierValidator : AbstractValidator<RetireProductIdentifierCommand>
{
    public RetireProductIdentifierValidator()
    {
        RuleFor(x => x.ProductIdentifierId).NotEmpty().WithMessage(ProductIdentifierCodes.Invalid);
        RuleFor(x => x.OperationId).NotEmpty().WithMessage(ProductIdentifierCodes.Invalid);
        RuleFor(x => x.Reason).Must(reason => reason?.Trim() is { Length: > 0 and <= ProductIdentifierCodes.MaximumReasonLength })
            .WithMessage(ProductIdentifierCodes.ReasonRequired);
    }
}
