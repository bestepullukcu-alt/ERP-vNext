using System.Net;
using Diten.Platform.API.Controllers;
using Diten.Platform.Domain.Enums;

namespace Diten.Platform.Application.Tests.Leave;

/// <summary>One write command's audit record, as the module's specification lists it.</summary>
public sealed record ExpectedEvent(string Event, AuditOperation Operation, string EntityType, string[] Before, string[] After);

/// <summary>
/// MOD-0280-FU02 — the tests' OWN copy of what the module's specification lists: commands with their events, reason codes
/// with their status, controller actions with their keys. Written as text on purpose: a constant of the module would agree
/// with itself. Every later slice adds its rows here; the scans in <see cref="LeaveGuardTests"/> do not change.
/// </summary>
internal static class LeaveExpectations
{
    private static readonly string[] EditableTypeFields =
        ["LabelText", "ReducesBalance", "RequiresApproval", "MaxDaysPerRequest", "CarryOverLimitDays"];

    public static readonly IReadOnlyDictionary<string, ExpectedEvent> Events = new Dictionary<string, ExpectedEvent>
    {
        ["CreateLeaveTypeCommand"] = new("leave.type.created", AuditOperation.Create, "LeaveType",
            [], ["Code", "Category", "Unit", .. EditableTypeFields]),
        ["UpdateLeaveTypeCommand"] = new("leave.type.updated", AuditOperation.Update, "LeaveType",
            EditableTypeFields, EditableTypeFields),
        ["ActivateLeaveTypeCommand"] = new("leave.type.activated", AuditOperation.Activate, "LeaveType", ["IsActive"], ["IsActive"]),
        ["DeactivateLeaveTypeCommand"] = new("leave.type.deactivated", AuditOperation.Deactivate, "LeaveType", ["IsActive"], ["IsActive"])
    };

    public static readonly IReadOnlyDictionary<string, HttpStatusCode> ReasonCodes = new Dictionary<string, HttpStatusCode>
    {
        ["LEAVE_TYPE_CODE_INVALID"] = HttpStatusCode.BadRequest,
        ["LEAVE_TYPE_CODE_IMMUTABLE"] = HttpStatusCode.BadRequest,
        ["LEAVE_TYPE_LABEL_REQUIRED"] = HttpStatusCode.BadRequest,
        ["LEAVE_TYPE_LABEL_TOO_LONG"] = HttpStatusCode.BadRequest,
        ["LEAVE_TYPE_CATEGORY_LOCKED"] = HttpStatusCode.BadRequest,
        ["LEAVE_TYPE_UNIT_UNSUPPORTED"] = HttpStatusCode.BadRequest,
        ["LEAVE_TYPE_MAX_DAYS_INVALID"] = HttpStatusCode.BadRequest,
        ["LEAVE_TYPE_CARRY_OVER_LIMIT_INVALID"] = HttpStatusCode.BadRequest,
        ["LEAVE_TYPE_UNPAID_REDUCES_BALANCE"] = HttpStatusCode.BadRequest,
        ["LEAVE_TYPE_NOT_FOUND"] = HttpStatusCode.NotFound,
        ["LEAVE_TYPE_CODE_DUPLICATE"] = HttpStatusCode.Conflict,
        ["LEAVE_CONCURRENCY_CONFLICT"] = HttpStatusCode.Conflict,
        ["LEAVE_WRITE_OUTCOME_UNKNOWN"] = HttpStatusCode.ServiceUnavailable
    };

    public static readonly IReadOnlyDictionary<string, string> ActionKeys = new Dictionary<string, string>
    {
        [nameof(LeaveController.GetTypes)] = "leave.types.read",
        [nameof(LeaveController.GetTypeById)] = "leave.types.read",
        [nameof(LeaveController.CreateType)] = "leave.types.manage",
        [nameof(LeaveController.UpdateType)] = "leave.types.manage",
        [nameof(LeaveController.ActivateType)] = "leave.types.manage",
        [nameof(LeaveController.DeactivateType)] = "leave.types.manage"
    };
}
