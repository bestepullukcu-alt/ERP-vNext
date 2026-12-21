namespace Diten.BuildingBlocks.CentralAudit;

/// <summary>
/// MOD-0021-FU03 DL-2 — an optional event name for a write declaration (e.g. <c>pvg.case-intake.created</c>). It must match
/// <c>^[a-z][a-z0-9-]*(\.[a-z][a-z0-9-]*)+$</c> (≤ 120) AND be in the service's
/// <see cref="ICentralAuditEventCatalog.EventNames"/>; otherwise the command is refused before it runs. It reaches the
/// record's <c>EventName</c> and Platform's <c>Metadata["eventName"]</c>. <see cref="ICentralAuditDeclaration"/> is unchanged.
/// </summary>
public interface ICentralAuditEventName : ICentralAuditDeclaration
{
    string CentralAuditEventName { get; }
}
