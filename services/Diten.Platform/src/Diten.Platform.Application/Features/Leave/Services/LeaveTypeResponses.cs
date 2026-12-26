using Diten.Platform.Application.Common;

namespace Diten.Platform.Application.Features.Leave.Services;

/// <summary>MOD-0280-FU02 — the refusals the leave type handlers share.</summary>
internal static class LeaveTypeResponses
{
    public static Response<LeaveTypeDto> NotFound(string correlationId)
        => Response<LeaveTypeDto>.Fail("Leave type not found.", 404, LeaveReasonCodes.TypeNotFound, correlationId);

    public static Response<LeaveTypeDto> Conflict(string correlationId)
        => Response<LeaveTypeDto>.Fail(
            "The leave type changed meanwhile; reload and retry.", 409, LeaveReasonCodes.ConcurrencyConflict, correlationId);

    /// <summary>The answer to a write that was not <see cref="LeaveWriteOutcome.Written"/>.</summary>
    public static Response<LeaveTypeDto> NotWritten(
        LeaveWriteOutcome outcome, Response<LeaveTypeDto> refused, string correlationId) => outcome switch
    {
        LeaveWriteOutcome.Refused => refused,
        LeaveWriteOutcome.LostRace => Conflict(correlationId),
        _ => Response<LeaveTypeDto>.Fail(
            "The write was not confirmed; read the leave type again.", 503, LeaveReasonCodes.WriteOutcomeUnknown, correlationId)
    };
}
