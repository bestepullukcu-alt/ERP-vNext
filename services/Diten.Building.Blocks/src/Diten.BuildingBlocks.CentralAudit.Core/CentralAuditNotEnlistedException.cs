namespace Diten.BuildingBlocks.CentralAudit;

/// <summary>
/// MOD-0021-FU03 DL-2 (F-8, AC-39) — a regulated command (<see cref="ICentralAuditRegulated"/>) did not enlist its event in
/// a Mongo transaction, so its success is NOT returned: its body succeeded without <c>CentralAuditTransaction.EnlistAsync</c>
/// (a <c>Failed</c> / <c>not-enlisted</c> record is written outside any transaction), or it declared "no change" with a
/// session that has no open transaction (nothing is written). A programming error; the message names the request type
/// only — no tenant, no id, no value.
/// </summary>
public sealed class CentralAuditNotEnlistedException : InvalidOperationException
{
    /// <summary>The library's reason code for this refusal (exempt from the service catalog).</summary>
    public const string Code = "not-enlisted";

    public CentralAuditNotEnlistedException(string requestType)
        : base($"Central audit ({Code}): the regulated command {requestType} did not enlist its central-audit event in a Mongo transaction; its success is not returned.")
    {
        RequestType = requestType;
    }

    public string RequestType { get; }

    public string ReasonCode => Code;
}
