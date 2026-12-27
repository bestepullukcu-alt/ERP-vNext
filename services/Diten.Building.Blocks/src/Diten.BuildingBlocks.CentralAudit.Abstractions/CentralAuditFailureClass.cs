namespace Diten.BuildingBlocks.CentralAudit;

/// <summary>
/// MOD-0021-FU03 DL-2 (G-c) — what a regulated command's <see cref="ICentralAuditRegulated.ClassifyFailure"/> says about a
/// failed result: <see cref="Failed"/>, <see cref="Denied"/> (only when the command's own code refused it) or
/// <see cref="NotRecorded"/> (a validation answer — not recorded). The reason is a bounded code
/// (<c>^[A-Za-z0-9_.-]{1,64}$</c>, in the service's <c>ICentralAuditEventCatalog.FailureReasons</c>); a code outside that
/// is recorded as <c>invalid-reason</c>, the raw value nowhere (K-8: a code, never a message).
/// </summary>
public sealed record CentralAuditFailureClass
{
    /// <summary>The record's <c>Outcome</c> for <see cref="Failed"/> (Platform <c>AuditOutcome.Failed</c>).</summary>
    public const string FailedOutcome = "Failed";

    /// <summary>The record's <c>Outcome</c> for <see cref="Denied"/> (Platform <c>AuditOutcome.Denied</c>).</summary>
    public const string DeniedOutcome = "Denied";

    private CentralAuditFailureClass(string? outcome, string? reasonCode)
    {
        Outcome = outcome;
        ReasonCode = reasonCode;
    }

    /// <summary>Nothing is recorded (e.g. a validation answer: the parent pack does not record validation failures).</summary>
    public static CentralAuditFailureClass NotRecorded { get; } = new(null, null);

    /// <summary><see cref="FailedOutcome"/> / <see cref="DeniedOutcome"/>; null for <see cref="NotRecorded"/>.</summary>
    public string? Outcome { get; }

    /// <summary>The bounded reason code the command gave; null for <see cref="NotRecorded"/>.</summary>
    public string? ReasonCode { get; }

    public bool IsRecorded => Outcome is not null;

    /// <summary>The command failed.</summary>
    public static CentralAuditFailureClass Failed(string reasonCode) => new(FailedOutcome, reasonCode);

    /// <summary>The command's own code refused it (an authorization decision taken inside the command).</summary>
    public static CentralAuditFailureClass Denied(string reasonCode) => new(DeniedOutcome, reasonCode);
}
