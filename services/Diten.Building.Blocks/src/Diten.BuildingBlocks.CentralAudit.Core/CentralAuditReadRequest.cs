namespace Diten.BuildingBlocks.CentralAudit;

/// <summary>
/// MOD-0021-FU03 DL-4 — what a single-entity read is recorded as. Names only, never values (AUD-001 §3).
/// <para><see cref="RequestType"/> is required and must be in the service catalog's
/// <see cref="ICentralAuditEventCatalog.ReadRequestTypes"/>; <see cref="EventName"/> is optional (format + catalog) and
/// reaches Platform as <c>Metadata["eventName"]</c>. The row's operation is always <c>Read</c> (the operation of
/// <see cref="Metadata"/> is not used).</para>
/// <para>There is deliberately NO tenant member and NO policy member: the tenant comes only from the caller's resolved
/// <see cref="ICentralAuditScope"/>, and a read record that cannot be written is never skipped.</para>
/// </summary>
public sealed record CentralAuditReadRequest(CentralAuditMetadata Metadata, string RequestType, string? EventName, Guid EntityId);
