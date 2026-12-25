namespace Diten.BuildingBlocks.CentralAudit;

/// <summary>
/// MOD-0021-FU03 DL-4 (AC-16, AC-31) — the record of a single-entity read could not be written (the outbox did not take
/// the row, or the caller has no resolved scope to file it under), so the data is NOT returned. The message carries no
/// tenant, no entity id and no field value; the cause is logged by the recorder.
/// </summary>
public sealed class CentralAuditUnavailableException : Exception
{
    public const string Code = "CentralAuditUnavailable";

    public CentralAuditUnavailableException()
        : base($"{Code}: the read record could not be written; the data is not returned.")
    {
    }
}
