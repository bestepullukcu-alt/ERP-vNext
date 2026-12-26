using Diten.Platform.Domain.Enums;

namespace Diten.Platform.Application.Features.Leave;

/// <summary>MOD-0280-FU02 — the module's permission keys. A key arrives here with the slice whose endpoint uses it.</summary>
public static class LeavePermissions
{
    /// <summary>Active leave types; the request form needs them.</summary>
    public const string TypesRead = "leave.types.read";

    /// <summary>HR: the type catalogue, inactive types included.</summary>
    public const string TypesManage = "leave.types.manage";
}

/// <summary>Stable reason codes. The screen translates them; the server's own sentence is never shown.</summary>
public static class LeaveReasonCodes
{
    public const string TypeCodeInvalid = "LEAVE_TYPE_CODE_INVALID";
    public const string TypeCodeDuplicate = "LEAVE_TYPE_CODE_DUPLICATE";
    public const string TypeCodeImmutable = "LEAVE_TYPE_CODE_IMMUTABLE";
    public const string TypeLabelRequired = "LEAVE_TYPE_LABEL_REQUIRED";
    public const string TypeLabelTooLong = "LEAVE_TYPE_LABEL_TOO_LONG";
    public const string TypeCategoryLocked = "LEAVE_TYPE_CATEGORY_LOCKED";
    public const string TypeUnitUnsupported = "LEAVE_TYPE_UNIT_UNSUPPORTED";
    public const string TypeUnpaidReducesBalance = "LEAVE_TYPE_UNPAID_REDUCES_BALANCE";
    public const string TypeMaxDaysInvalid = "LEAVE_TYPE_MAX_DAYS_INVALID";
    public const string TypeCarryOverLimitInvalid = "LEAVE_TYPE_CARRY_OVER_LIMIT_INVALID";
    public const string TypeNotFound = "LEAVE_TYPE_NOT_FOUND";

    public const string ConcurrencyConflict = "LEAVE_CONCURRENCY_CONFLICT";
    public const string WriteOutcomeUnknown = "LEAVE_WRITE_OUTCOME_UNKNOWN";
}

/// <summary>The business events of the audit trail. The record has no field for the name; it travels under
/// <see cref="LeaveModule.EventKey"/> in the metadata.</summary>
public static class LeaveEvents
{
    public const string TypeCreated = "leave.type.created";
    public const string TypeUpdated = "leave.type.updated";
    public const string TypeActivated = "leave.type.activated";
    public const string TypeDeactivated = "leave.type.deactivated";
}

public static class LeaveLimits
{
    public const int LabelMaxLength = 200;
    public const decimal MaxDays = 365m;
    public const int DefaultPageSize = 25;
    public const int MaxPageSize = 100;
}

/// <summary>What every command of the module shares.</summary>
public static class LeaveModule
{
    public const string AuditSourceModule = "leave";

    /// <summary>The platform has no HCM audit category; this is the one MOD-0280-FU01 uses for the same reason.
    /// <see cref="AuditSourceModule"/> tells the modules apart.</summary>
    public const AuditCategory AuditCategoryValue = AuditCategory.Tasks;

    public const string EventKey = "event";

    public static Guid? Correlation(string? correlationId) => Guid.TryParse(correlationId, out var id) ? id : null;
}

// ── Requests ────────────────────────────────────────────────────────────────────────────────────────────────

/// <summary>The fields create and update share, for the rules they share.</summary>
public interface ILeaveTypeFields
{
    string? LabelText { get; }
    string? Category { get; }
    bool? ReducesBalance { get; }
    decimal? MaxDaysPerRequest { get; }
    decimal? CarryOverLimitDays { get; }
}

/// <summary><paramref name="Category"/> is annual, excuse, unpaid or other; <paramref name="Unit"/> is day.
/// <paramref name="ReducesBalance"/> is required; <paramref name="RequiresApproval"/> left out means true.</summary>
public sealed record CreateLeaveTypeRequest(
    string? Code,
    string? LabelText,
    string? Category,
    string? Unit,
    bool? ReducesBalance,
    bool? RequiresApproval,
    decimal? MaxDaysPerRequest,
    decimal? CarryOverLimitDays) : ILeaveTypeFields;

/// <summary>Replaces the editable fields. <paramref name="Category"/> and <paramref name="Unit"/> must repeat the stored
/// values; <paramref name="Code"/> may be left out, but a different one is refused. <paramref name="ReducesBalance"/> is
/// required. <paramref name="RequiresApproval"/> left out means true here too, NOT "keep the stored value".</summary>
public sealed record UpdateLeaveTypeRequest(
    int? ExpectedVersion,
    string? Code,
    string? LabelText,
    string? Category,
    string? Unit,
    bool? ReducesBalance,
    bool? RequiresApproval,
    decimal? MaxDaysPerRequest,
    decimal? CarryOverLimitDays) : ILeaveTypeFields;

/// <summary>The body of activate and deactivate.</summary>
public sealed record LeaveTypeStateRequest(int? ExpectedVersion);

// ── Responses ───────────────────────────────────────────────────────────────────────────────────────────────

public sealed record LeaveTypeDto(
    Guid Id,
    string Code,
    string LabelText,
    string Category,
    string Unit,
    bool ReducesBalance,
    bool RequiresApproval,
    decimal? MaxDaysPerRequest,
    decimal? CarryOverLimitDays,
    bool IsActive,
    bool HasEntitlements,
    int Version);

public sealed record LeaveTypeListDto(IReadOnlyList<LeaveTypeDto> Items, int Page, int PageSize, long TotalCount);
