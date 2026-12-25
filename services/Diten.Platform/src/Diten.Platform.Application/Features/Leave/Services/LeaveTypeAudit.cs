using Diten.Platform.Domain.Entities.Leave;

namespace Diten.Platform.Application.Features.Leave.Services;

/// <summary>MOD-0280-FU02 — the fields each leave type event carries. An empty limit is left out, so a cleared one is in the
/// values before and missing after.</summary>
public static class LeaveTypeAudit
{
    public static Dictionary<string, object?> CreatedFields(LeaveType type)
    {
        var fields = EditableFields(type);
        fields[nameof(LeaveType.Code)] = type.Code;
        fields[nameof(LeaveType.Category)] = LeaveTypeRules.TextOf(type.Category);
        fields[nameof(LeaveType.Unit)] = LeaveTypeRules.TextOf(type.Unit);
        return fields;
    }

    public static Dictionary<string, object?> EditableFields(LeaveType type)
    {
        var fields = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            [nameof(LeaveType.LabelText)] = type.LabelText,
            [nameof(LeaveType.ReducesBalance)] = type.ReducesBalance,
            [nameof(LeaveType.RequiresApproval)] = type.RequiresApproval
        };
        if (type.MaxDaysPerRequest is { } maxDays)
        {
            fields[nameof(LeaveType.MaxDaysPerRequest)] = maxDays;
        }

        if (type.CarryOverLimitDays is { } carryOver)
        {
            fields[nameof(LeaveType.CarryOverLimitDays)] = carryOver;
        }

        return fields;
    }

    public static Dictionary<string, object?> StateFields(LeaveType type)
        => new(StringComparer.Ordinal) { [nameof(LeaveType.IsActive)] = type.IsActive };
}
