namespace Diten.BuildingBlocks.CentralAudit;

/// <summary>
/// MOD-0021-FU03 DL-4 (G-b, K-1) — the SINGLE-ENTITY read record: the recorder calls <paramref name="load"/>, writes the
/// read row, and hands the data over only after the row is in the service's outbox. The order is the API's, not the
/// caller's: there is no other way to the data.
/// <list type="bullet">
/// <item>Checked BEFORE <c>load</c>: the entity type and id, the request type (service catalog
/// <see cref="ICentralAuditEventCatalog.ReadRequestTypes"/>), the event name (format + catalog), a resolved caller scope.
/// A refusal never echoes the refused value.</item>
/// <item><c>load</c> returns <c>null</c> (not found, or another tenant's entity — the same answer) → no row, <c>null</c>.</item>
/// <item>Otherwise one insert outside any transaction (<see cref="CentralAuditOutboxStatus.PendingV2"/>,
/// operation <c>Read</c>, outcome <c>Succeeded</c>, tenant from <see cref="ICentralAuditScope"/> only), then the data.</item>
/// <item>The row cannot be written → <see cref="CentralAuditUnavailableException"/>; the data is not returned. There is no
/// best-effort mode (closed-fail, K-1 / K-16 / K-16b).</item>
/// </list>
/// List reads do not use this surface.
/// </summary>
public interface ICentralAuditReadRecorder
{
    Task<T?> RecordReadAsync<T>(CentralAuditReadRequest request, Func<CancellationToken, Task<T?>> load, CancellationToken ct);
}
