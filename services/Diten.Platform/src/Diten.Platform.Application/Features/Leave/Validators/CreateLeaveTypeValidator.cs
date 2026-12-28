using Diten.Platform.Application.Features.Leave.Commands;
using Diten.Platform.Application.Features.Leave.Services;
using FluentValidation;

namespace Diten.Platform.Application.Features.Leave.Validators;

/// <summary>MOD-0280-FU02 — the shape of a new leave type.</summary>
public sealed class CreateLeaveTypeValidator : AbstractValidator<CreateLeaveTypeCommand>
{
    public CreateLeaveTypeValidator()
    {
        RuleFor(x => x.Request.Code)
            .Must(LeaveTypeRules.IsValidCode)
            .WithErrorCode(LeaveReasonCodes.TypeCodeInvalid)
            .WithMessage("The code is 2 to 32 characters: a capital letter, then capital letters, digits or '_'.");

        RuleFor(x => x.Request.Category)
            .Must(category => LeaveTypeRules.TryParseCategory(category, out _))
            .WithErrorCode(LeaveReasonCodes.TypeCategoryLocked)
            .WithMessage("The category is annual, excuse, unpaid or other.");

        RuleFor(x => x.Request.Unit)
            .Must(unit => string.Equals(unit, LeaveTypeRules.DayUnit, StringComparison.Ordinal))
            .WithErrorCode(LeaveReasonCodes.TypeUnitUnsupported)
            .WithMessage("The unit is day.");

        this.AddLeaveTypeFieldRules(x => x.Request);
    }
}
