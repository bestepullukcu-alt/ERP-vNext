using Diten.Platform.Application.Features.Leave.Services;
using Diten.Platform.Domain.Enums.Leave;
using FluentValidation;

namespace Diten.Platform.Application.Features.Leave.Validators;

/// <summary>MOD-0280-FU02 — the rules create and update share. No message repeats what the caller sent.</summary>
internal static class LeaveTypeFieldRules
{
    public static void AddLeaveTypeFieldRules<T>(this AbstractValidator<T> validator, Func<T, ILeaveTypeFields> fields)
    {
        validator.RuleFor(x => x)
            .Must(x => !string.IsNullOrWhiteSpace(fields(x).LabelText))
            .WithErrorCode(LeaveReasonCodes.TypeLabelRequired)
            .WithMessage("A leave type needs a label.")
            .OverridePropertyName(nameof(ILeaveTypeFields.LabelText));

        validator.RuleFor(x => x)
            .Must(x => (fields(x).LabelText?.Trim().Length ?? 0) <= LeaveLimits.LabelMaxLength)
            .WithErrorCode(LeaveReasonCodes.TypeLabelTooLong)
            .WithMessage("A label is at most 200 characters.")
            .OverridePropertyName(nameof(ILeaveTypeFields.LabelText));

        // Left out is not false: the caller has to say it. The field has one named code and the platform's
        // answer carries no field name, so this sentence names the field and tells a missing value from the unpaid rule below.
        validator.RuleFor(x => x)
            .Must(x => fields(x).ReducesBalance.HasValue)
            .WithErrorCode(LeaveReasonCodes.TypeUnpaidReducesBalance)
            .WithMessage("reducesBalance is required: say whether leave of this type is taken off the balance.")
            .OverridePropertyName(nameof(ILeaveTypeFields.ReducesBalance));

        validator.RuleFor(x => x)
            .Must(x => !(fields(x).ReducesBalance == true
                         && LeaveTypeRules.TryParseCategory(fields(x).Category, out var category)
                         && category == LeaveCategory.Unpaid))
            .WithErrorCode(LeaveReasonCodes.TypeUnpaidReducesBalance)
            .WithMessage("An unpaid leave type cannot reduce the balance.")
            .OverridePropertyName(nameof(ILeaveTypeFields.ReducesBalance));

        validator.RuleFor(x => x)
            .Must(x => LeaveTypeRules.IsValidMaxDays(fields(x).MaxDaysPerRequest))
            .WithErrorCode(LeaveReasonCodes.TypeMaxDaysInvalid)
            .WithMessage("The longest request is empty, or 0.5 to 365 days in steps of 0.5.")
            .OverridePropertyName(nameof(ILeaveTypeFields.MaxDaysPerRequest));

        validator.RuleFor(x => x)
            .Must(x => LeaveTypeRules.IsValidCarryOverLimit(fields(x).CarryOverLimitDays, fields(x).ReducesBalance == true))
            .WithErrorCode(LeaveReasonCodes.TypeCarryOverLimitInvalid)
            .WithMessage("The carry-over limit is empty, or 0 to 365 days in steps of 0.5 for a type that reduces the balance.")
            .OverridePropertyName(nameof(ILeaveTypeFields.CarryOverLimitDays));
    }
}
